namespace MedExchange.Common.Concretes.Services.FileService
{
    public class FileService : IFileService
    {
        private readonly IBaseUnitOfWork<FileDetails> _fileDetailsUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IValidator<FileUploadDto> _fileUploadDtoValidator;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDataProtector _dataProtector;

        public FileService(IBaseUnitOfWork<FileDetails> fileDetailsUnitOfWork,
            IGenericService genericService, IValidator<FileUploadDto> fileUploadDtoValidator,
            IDataProtectionProvider dataProtectionProvider, IWebHostEnvironment webHostEnvironment)
        {
            _fileDetailsUnitOfWork = fileDetailsUnitOfWork;
            _genericService = genericService;
            _fileUploadDtoValidator = fileUploadDtoValidator;
            _webHostEnvironment = webHostEnvironment;
            _dataProtector = dataProtectionProvider.CreateProtector("MedExchange.BAL.IdentificationService");
        }

        public async Task<Response> DeleteFileById(Guid id)
        {
            var file = await _fileDetailsUnitOfWork.ReadByIdAsync(id);
            if (file is null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.File));

            await _fileDetailsUnitOfWork.DeleteAsync(file.Id);

            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.File));
        }

        public async Task<OneOf<FileDownloadDto, Response>> DownloadFileById(Guid id)
        {
            var result = await _genericService.GetRecordExist(_fileDetailsUnitOfWork, e => e.Id == id);
            if (result.IsT0)
            {
                var file = result.AsT0;
                var filePath = file.FilePath;
                var fullpath = Path.Combine(Directory.GetCurrentDirectory(), filePath);
                if (!File.Exists(fullpath))
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.File));

                using var fileStream = new FileStream(fullpath, FileMode.Open);
                var memoryStream = new MemoryStream();
                await fileStream.CopyToAsync(memoryStream);
                memoryStream.Position = 0;

                return new FileDownloadDto
                {
                    FileStream = memoryStream,
                    ContentType = Constants.ContentType,
                    FileDownloadName = result.AsT0.Name,
                };
            }
            else
            {
                return result.AsT1;
            }
        }

        public async Task<OneOf<string, Response>> GetFileAsync([Required] Guid id)
        {
            var imageUrl = string.Empty;
            var result = await _genericService.GetRecordExist(_fileDetailsUnitOfWork, e => e.Id == id);
            var hostUrl = Routes.GetHostUrl();

            if (result.IsT1)
                return result.AsT1;
            var file = result.AsT0;
            var imagePath = file.FilePath;
            imageUrl = $"{hostUrl}/{imagePath}";
            return imageUrl;
        }

        public async Task<OneOf<FileBase64ReadDto, Response>> GetFileBase64Async([Required] Guid id)
        {
            // Fetch file details along with FilePropertyName
            var fileDetails = await _fileDetailsUnitOfWork.GetSelectedColumnsByCondition(
                fd => fd.Id == id,
                fd => new { fd.Id, fd.Name, fd.FilePath, fd.FilePropertyName }
            );

            if (fileDetails == null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.File));

            string fullPath = Path.Combine(Directory.GetCurrentDirectory(), fileDetails.FilePath);
            if (!File.Exists(fullPath))
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.File));

            byte[] fileBytes = await File.ReadAllBytesAsync(fullPath);

            // Check if the file needs decryption
            if (fileDetails.FilePropertyName == FilePropertyName.DriverLicense ||
                fileDetails.FilePropertyName == FilePropertyName.Passport ||
                fileDetails.FilePropertyName == FilePropertyName.Selfie)
            {
                try
                {
                    fileBytes = _dataProtector.Unprotect(fileBytes); // ?? Decrypt file
                }
                catch (Exception ex)
                {
                    fileBytes = null;
                    return await _genericService.CreateResponse(ResponseMessages.Error, $"Decryption failed: {ex.Message}");
                }
            }

            // Convert to Base64
            string fileContent = Convert.ToBase64String(fileBytes);

            var fileDto = new FileBase64ReadDto
            {
                Id = fileDetails.Id,
                Name = fileDetails.Name,
                FileContent = fileContent,
                ContentType = GetContentType(fileDetails.FilePath),
                FileExtension = Path.GetExtension(fileDetails.FilePath)
            };

            fileBytes = null;

            return fileDto;
        }

        private string GetContentType(string filePath)
        {
            var provider = new FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(filePath, out string contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }

        public async Task<OneOf<FileForReadDto, Response>> GetFileDetails(Guid id)
        {
            var result = await _genericService.CheckRecordExist(_fileDetailsUnitOfWork, e => e.Id == id, ResponseMessages.File, false);
            if (result is not null) return result;

            return await _fileDetailsUnitOfWork.GetSelectedColumnsByCondition(fd => fd.Id == id, fd => new FileForReadDto { BaseId = fd.Id, FileName = fd.Name });
        }

        public async Task<OneOf<FileUploadForReadDto, Response>> UploadFileAsync(FileUploadDto dto, bool IsPublic, string updatedFileName = null)
        {
            try
            {
                ValidationResult validationResult = await _fileUploadDtoValidator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    var errorMessages = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
                    return new Response
                    {
                        Status = ResponseMessages.Error,
                        Message = errorMessages
                    };
                }

                var fileData = dto.FileDetails;
                var filePropertyName = dto.FilePropertyName;

                var folderName = Constants.FolderName;
                var pathToSave = string.Empty;
                if (IsPublic)
                    pathToSave = Path.Combine(_webHostEnvironment.WebRootPath, folderName);
                else pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);

                if (!Directory.Exists(pathToSave))
                    Directory.CreateDirectory(pathToSave);

                var now = DateTime.UtcNow;
                var fileName = updatedFileName ?? ContentDispositionHeaderValue.Parse(fileData.ContentDisposition).FileName.Trim('"');
                var fileExtension = Path.GetExtension(fileName);
                Random random = new();
                string randomDigits = string.Concat(Enumerable.Range(0, 10).Select(_ => random.Next(0, 10).ToString()));
                var newFileName = $"{randomDigits}{now:yyyyMMddHHmmssfff}{fileExtension}";
                var fullPath = Path.Combine(pathToSave, newFileName);
                var dbPath = Path.Combine(folderName, newFileName);

                if (updatedFileName == null)
                {
                    byte[] fileBytes;

                    using (var memoryStream = new MemoryStream())
                    {
                        await fileData.CopyToAsync(memoryStream);
                        fileBytes = memoryStream.ToArray();
                    }

                    // Check if the file should be encrypted
                    if (filePropertyName == FilePropertyName.DriverLicense ||
                        filePropertyName == FilePropertyName.Passport ||
                        filePropertyName == FilePropertyName.Selfie)
                    {
                        fileBytes = _dataProtector.Protect(fileBytes);
                    }

                    // Save the file (encrypted or normal)
                    await File.WriteAllBytesAsync(fullPath, fileBytes);
                    fileBytes = null;
                }
                else
                {
                    // Create a temporary file path
                    var tempFilePath = Path.Combine(pathToSave, $"temp_{newFileName}");

                    // Using iText to edit the PDF before saving it
                    using (var pdfReader = new PdfReader(fileData.OpenReadStream()))
                    using (var pdfWriter = new PdfWriter(tempFilePath))
                    using (var pdfDoc = new PdfDocument(pdfReader, pdfWriter))
                    {
                        var document = new Document(pdfDoc);
                        PdfPage firstPage = pdfDoc.GetPage(1);
                        iText.Kernel.Geom.Rectangle pageSize = firstPage.GetPageSize();

                        Color color = new DeviceRgb(102, 102, 102);
                        PdfFont helveticaFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

                        string pattern = @"^\d+";
                        Match orderTrackingNumber = Regex.Match(updatedFileName, pattern);

                        Paragraph customText = new Paragraph()
                        .Add(new Text("Order Number: ")
                            .SetFont(helveticaFont)
                            .SetFontSize(15)
                            .SetFontColor(new DeviceRgb(0, 0, 0))
                            .SetTextAlignment(TextAlignment.LEFT))
                        .Add(new Text(orderTrackingNumber.Value)
                            .SetFont(helveticaFont)
                            .SetFontSize(15)
                            .SetFontColor(new DeviceRgb(102, 102, 102))
                            .SetTextAlignment(TextAlignment.LEFT));

                        float xPosition = 41f;
                        float yPosition = 644f;

                        document.ShowTextAligned(customText, xPosition, yPosition,
                            1, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);

                        // Loop through all pages and add the text at the footer
                        int numberOfPages = pdfDoc.GetNumberOfPages();
                        for (int pageIndex = 1; pageIndex <= numberOfPages; pageIndex++)
                        {
                            PdfPage page = pdfDoc.GetPage(pageIndex);
                            iText.Kernel.Geom.Rectangle pageSize_ = page.GetPageSize();

                            // Define footer position (left side at the bottom of the page)
                            float xPosition_ = 75f;  // Left margin
                            float yPosition_ = 6.5f;   // Distance from the bottom (footer position)

                            Paragraph customText_ = new Paragraph(orderTrackingNumber.Value)
                             .SetFont(helveticaFont)
                             .SetFontSize(8)
                             .SetFontColor(color)
                             .SetTextAlignment(TextAlignment.LEFT);

                            // Add the text to the footer of each page
                            document.ShowTextAligned(customText_, xPosition_, yPosition_,
                                pageIndex, TextAlignment.LEFT, VerticalAlignment.BOTTOM, 0);
                        }
                    }

                    // Replace the original file with the modified one
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);

                    File.Move(tempFilePath, fullPath); // Rename temp file to the original file   
                }

                var fileDetails = new FileDetails
                {
                    Name = fileName,
                    FilePropertyName = (FilePropertyName)dto.FilePropertyName,
                    FileType = (FileType)dto.FileType,
                    FilePath = dbPath,
                    CreatedAt = DateTime.UtcNow
                };

                var createdFile = await _fileDetailsUnitOfWork.CreateAsync(fileDetails);
                var fileDataDto = createdFile.Adapt<FileUploadForReadDto>();
                fileDataDto.Name = fileName;
                fileDataDto.ImagePropertyName = Enum.GetName(typeof(FilePropertyName), fileDetails.FilePropertyName);

                return fileDataDto;
            }
            catch (Exception) { throw; }
        }

        public async Task<OneOf<ZippedFileDownloadDto, Response>> DownloadFilesByIds(List<Guid> ids)
        {
            var files = new List<FileDetails>();

            foreach (var id in ids)
            {
                var result = await _genericService.GetRecordExist(_fileDetailsUnitOfWork, e => e.Id == id);

                if (result.IsT0)
                {
                    files.Add(result.AsT0);
                }
            }

            if (files.Count == 0)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.File));
            }

            using (MemoryStream memoryStream = new())
            {
                using (ZipArchive zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var file in files)
                    {
                        var filePath = file.FilePath;
                        var fullpath = Path.Combine(Directory.GetCurrentDirectory(), filePath);

                        if (File.Exists(fullpath))
                        {
                            var entry = zipArchive.CreateEntry(file.Name);

                            using (FileStream fileStream = new(fullpath, FileMode.Open))
                            using (Stream entryStream = entry.Open())
                            {
                                fileStream.CopyTo(entryStream);
                            }
                        }
                    }
                }

                var content = new StreamContent(new MemoryStream(memoryStream.ToArray()));
                content.Headers.ContentType = new MediaTypeHeaderValue("application/zip");
                content.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment")
                {
                    FileName = "OrderResultsFile.zip"
                };

                return new ZippedFileDownloadDto
                {
                    StreamContent = content
                };
            }
        }

        public async Task<string> GetFilePropertyNameById(Guid id)
        {
            var fileType = await _fileDetailsUnitOfWork.
                GetSelectedColumnsByCondition(f => f.Id == id, f => f.FilePropertyName);
            return Enum.GetName(typeof(FilePropertyName), fileType);
        }
    }
}