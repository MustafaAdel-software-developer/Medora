using Microsoft.AspNetCore.DataProtection;

namespace MedExchange.PL.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Produces("application/json")]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private readonly IFileService _fileService;
        private readonly IBaseUnitOfWork<FileDetails> _fileDetailsUnitOfWork;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IDataProtector _dataProtector;

        /// <summary>
        /// Initializes a new instance of the <see cref="FilesController"/> class.
        /// </summary>
        /// <param name="fileService">The file service for handling file operations.</param>
        /// <param name="fileDetailsUnitOfWork">The unit of work for managing file details.</param>
        public FilesController(IFileService fileService, IBaseUnitOfWork<FileDetails> fileDetailsUnitOfWork, 
            IWebHostEnvironment webHostEnvironment, IDataProtectionProvider dataProtectionProvider)
        {
            _fileService = fileService;
            _fileDetailsUnitOfWork = fileDetailsUnitOfWork;
            _webHostEnvironment = webHostEnvironment;
            _dataProtector = dataProtectionProvider.CreateProtector("MedExchange.BAL.IdentificationService");
        }

        /// <summary>
        /// Retrieves a file asynchronously by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the file to retrieve.</param>
        /// <returns>Returns the file if found, or a not found response.</returns>
        [NonAction]
        [HttpGet("GetFileAsync/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetFileAsync(Guid id)
        {
            var result = await _fileService.GetFileAsync(id);
            return result.IsT0 ? Ok(result.AsT0) : NotFound(result.AsT1);
        }
        //[AllowAnonymous]
        //[HttpPost("MovePublicResources")]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        //public async Task<ActionResult> MovePublicResourcesAsync()
        //{
        //    try
        //    {
        //        var movedFileCount = await ProductionService.MovePublicResources(_webHostEnvironment, _fileDetailsUnitOfWork);

        //        return Ok($"{movedFileCount} File moved successfully.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, $"Error moving files: {ex.Message}");
        //    }
        //}
        [AllowAnonymous]
        [HttpPost("EncryptOldProviderVerification")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> EncryptOldProviderVerification()
        {
            try
            {
                var encryptedFileCount = await ProductionService.EncryptOldProviderVerification(_dataProtector, _fileDetailsUnitOfWork);

                return Ok($"{encryptedFileCount} Files were encrypted successfully!");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error encrypting files: {ex.Message}");
            }
        }
        /// <summary>
        /// Uploads a file asynchronously.
        /// </summary>
        /// <param name="fileDetails">The details of the file to upload.</param>
        /// <returns>Returns a success response if the file is uploaded successfully, or a bad request response if an error occurs.</returns>
        /// 
        [NonAction]
        [DisableRequestSizeLimit]
        [HttpPost("UploadFileAsync")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> UploadFileAsync([Required][FromForm] FileUploadDto fileDetails)
        {
            var result = await _fileService.UploadFileAsync(fileDetails, false);
            return result.IsT0 ? Ok(result.AsT0) : BadRequest(result.AsT1);
        }

        /// <summary>
        /// Downloads a file asynchronously by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the file to download.</param>
        /// <returns>Returns the file as a downloadable response if found, or a not found response.</returns>
        [NonAction]
        [HttpGet("DownloadFileAsync/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadFileAsync(Guid id)
        {
            var result = await _fileService.DownloadFileById(id);
            if (result.IsT0)
            {
                var fileResult = result.AsT0;
                return File(fileResult.FileStream, fileResult.ContentType, fileResult.FileDownloadName);
            }
            return NotFound(result.AsT1);
        }

        /// <summary>
        /// Delete file by its id.
        /// </summary>
        /// <param name="id">The unique identifier of the file to delete.</param>
        /// <returns>Returns response OK 200 with message.</returns>
        /// <returns>Returns response NotFound 404 with message file is not found.</returns>
        [NonAction]
        [HttpDelete("DeleteFile/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteFile([Required] Guid id)
        {
            var result = await _fileService.DeleteFileById(id);
            return result.Status == ResponseMessages.Error ? NotFound(result) : Ok(result);
        }
    }
}