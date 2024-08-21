namespace MedExchange.BAL.Domains.EntityDocument.Concretes.Services
{
    public class EntityDocumentsService : IEntityDocumentsService
    {
        private readonly IEntityUnitOfWork _entityUnitOfWork;
        private readonly IGenericService _genericService;
        private readonly IEntityDocumentsUnitOfWork _entityDocumentsUnitOfWork;
        private readonly IFileService _fileService;
        private readonly ICurrentUser _currentUser;
        private readonly IServicesUnitOfWork _servicesUnitOfWork;
        private readonly IOrdersUnitOfWork _ordersUnitOfWork;
        private readonly IBaseUnitOfWork<OrderDocuments> _orderDocumentsUnitOfWork;
        private readonly IEncryptionService _encryptionService;
        private readonly IEmailService _emailService;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IConfiguration _configuration;
        private readonly ILanguagesUnitOfWork _languagesUnitOfWork;

        public EntityDocumentsService(
            IEntityUnitOfWork entityUnitOfWork, IGenericService genericService,
            IEntityDocumentsUnitOfWork entityDocumentsUnitOfWork, IFileService fileService,
            ICurrentUser currentUser, IServicesUnitOfWork servicesUnitOfWork, IConfiguration configuration,
            IOrdersUnitOfWork ordersUnitOfWork, IBaseUnitOfWork<OrderDocuments> orderDocumentsUnitOfWork,
            IEncryptionService encryptionService, IEmailService emailService, IWebHostEnvironment webHostEnvironment, ILanguagesUnitOfWork languagesUnitOfWork)
        {
            _entityUnitOfWork = entityUnitOfWork;
            _genericService = genericService;
            _entityDocumentsUnitOfWork = entityDocumentsUnitOfWork;
            _fileService = fileService;
            _currentUser = currentUser;
            _servicesUnitOfWork = servicesUnitOfWork;
            _ordersUnitOfWork = ordersUnitOfWork;
            _orderDocumentsUnitOfWork = orderDocumentsUnitOfWork;
            _encryptionService = encryptionService;
            _emailService = emailService;
            _webHostEnvironment = webHostEnvironment;
            _configuration = configuration;
            _languagesUnitOfWork = languagesUnitOfWork;
        }

        public async Task<OneOf<EntityDocumentsForReadDto, Response>> CreateEntityDocumentsAsync(Guid entityId, EntityDocumentsForCreateDto dto)
        {
            var entityResult = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden, null, false);
            if (entityResult is not null)
                return entityResult;
            var document = dto.Adapt<EntityDocuments>();

            var fileExtensionCheck = await CheckDocumentExtensions(dto.Document.FileDetails);
            if (fileExtensionCheck is not null) return fileExtensionCheck;

            var documentFileResult = await _fileService
            .UploadFileAsync(dto.Document, false);
            if (documentFileResult.IsT1)
                return documentFileResult.AsT1;
            document.DocumentId = documentFileResult.AsT0.Id;
            document.EntityId = entityId;
            var createdEntityDocuments = await _entityDocumentsUnitOfWork.CreateAsync(document);
            var entityDocumentsDto = createdEntityDocuments.Adapt<EntityDocumentsForReadDto>();
            return entityDocumentsDto;
        }

        public async Task<Response> SendOrderDocuments(Guid orderId, string email = null)
        {
            var docsResult = await GetOrderDocumentsDetailsForEmail(orderId);
            if (docsResult.IsT1 || (docsResult.IsT0 && docsResult.AsT0.Count == 0))
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidSendingEmail);

            var orderDetails = await _ordersUnitOfWork
              .GetSelectedColumnsByCondition(o => o.Id == orderId, o => new { ServiceEntityId = o.Service.EntityId, ServiceName = o.Service.Name, o.PatientEmail, o.PatientName, o.OrderTrackingNumber });

            var toName = "Dear Valued Recipient";
            var toEmail = email;

            if (email == null)
            {
                var entityCertificate = _encryptionService.ReadCertificate(orderDetails.ServiceEntityId.ToString());

                toEmail = orderDetails.PatientEmail != null ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), orderDetails.PatientEmail) : null;
                toName = orderDetails.PatientName != null ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), orderDetails.PatientName) : null;
            }

            

            if (!string.IsNullOrWhiteSpace(toEmail) && docsResult.IsT0)
            {
                var legalInfo = await _genericService.GetGlobalInfo();
                var technicalSupportPhone = legalInfo.TechnicalSupportPhoneNumber;
                var supportEmail = legalInfo.SupportEmail;
                string MedExchangeCorporateAddress = legalInfo.MedExchangeCorporateAddress.ToString();

                var docs = docsResult.AsT0;
                var rows = new StringBuilder();
                bool alternate = false;

                foreach (var d in docs)
                {
                    var bg = alternate ? " style='background:#fafafa;'" : "";
                    rows.Append($@"
                        <tr{bg}>
                          <td style='width:30%;padding:8px;text-align:center;border-bottom:1px solid #eee;'>{System.Net.WebUtility.HtmlEncode(d.DocumentTitle)}</td>
                          <td style='width:60%;padding:8px;text-align:center;border-bottom:1px solid #eee;'>{System.Net.WebUtility.HtmlEncode(d.DocumentDescription ?? "")}</td>
                          <td style='width:10%;padding:8px;text-align:center;border-bottom:1px solid #eee;'>
                            <a href='{d.DocumentUrl}' target='_blank' style='text-decoration:none;color:#ec0867;'>Download</a>
                          </td>
                        </tr>");
                    alternate = !alternate;
                }

                // If no docs, polite note
                if (docs.Count == 0)
                {
                    rows.Append(@"
                      <tr>
                          <td colspan='3' style='padding:12px;text-align:center;color:#777;'>No documents are available for this order.</td>
                      </tr>");
                }

                //var url = $"{Routes.DownloadOrderDocuments(_webHostEnvironment)}/{orderId}";

                var formattedEmailBody = string.Format(ResponseMessages.ServiceInstructionsDocumentsEmailToPatient,
                  toName, orderDetails.ServiceName, orderDetails.OrderTrackingNumber, rows.ToString(), technicalSupportPhone,
                  supportEmail, MedExchangeCorporateAddress);

                var message = new EmailSender(new string[] { toEmail! }, ResponseMessages.ServiceInstructionsDocuments, formattedEmailBody, nameof(ResponseMessages.ServiceInstructionsDocumentsEmailToPatient));

                if (!string.IsNullOrWhiteSpace(email))
                {
                    message = new EmailSender(new string[] { email! }, ResponseMessages.ServiceInstructionsDocuments, formattedEmailBody, nameof(ResponseMessages.ServiceInstructionsDocumentsEmailToPatient));
                }

                var emailResult = await _emailService.SendEmail(message, ToType.Patient);

                if (!emailResult)
                    return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidSendingEmail);

                return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.EmailSent);
            }

            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidSendingEmail);
        }

        public async Task<OneOf<List<ItemInServicesDto>, Response>> DeleteEntityDocuments(Guid id)
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());
            var documentEntityId = await _entityDocumentsUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == id, i => i.EntityId);
            if (documentEntityId != entityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var result = await _genericService.CheckRecordExist(_entityDocumentsUnitOfWork, e => e.Id == id, null, false);
            if (result is not null)
                return result;
            var entityServices = await _servicesUnitOfWork.ReadRecordsByExpressionAsync(s => s.EntityId == entityId);
            var documentsInServices = new List<ItemInServicesDto>();
            if (entityServices is not null)
            {
                foreach (var entityService in entityServices)
                {
                    if (entityService.ServiceJson.Contains(id.ToString()))
                    {
                        var documentsInService = new ItemInServicesDto();
                        documentsInService.Name = entityService.Name;
                        documentsInService.Id = entityService.Id;
                        documentsInService.IsTemplate = entityService.IsTemplate;
                        documentsInServices.Add(documentsInService);
                    }
                }
            }
            if (documentsInServices.Count > 0)
                return documentsInServices;
            await _entityDocumentsUnitOfWork.DeleteAsync(id);
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.EntityDocuments));
        }

        public async Task<OneOf<List<EntityDocumentsForReadDto>, Response>> GetDocumentsDetailsByIds(List<Guid> ids)
        {
            var documents = await _entityDocumentsUnitOfWork.ReadRecordsByExpressionAsync(ed => ids.Contains(ed.Id));

            if (documents == null)
            {
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.NotFound(ResponseMessages.EntityDocuments));
            }

            var docLanguageIds = documents
              .Where(d => d.DocLanguageId != null)
              .Select(d => d.DocLanguageId.Value)
              .Distinct()
              .ToList();

            var languages = await _languagesUnitOfWork.ReadRecordsByExpressionAsync(l => docLanguageIds.Contains(l.Id));
            var languageDict = languages.ToDictionary(l => l.Id, l => l.Name);

            var documentsReadDto = documents.Select(document => new EntityDocumentsForReadDto
            {
                Id = document.Id,
                DocumentTitle = document.DocumentTitle,
                DocumentDescription = document.ExternalDescription,
                DocLanguageId = document.DocLanguageId,
                Language = document.DocLanguageId != null && languageDict.ContainsKey(document.DocLanguageId.Value)
                ? languageDict[document.DocLanguageId.Value]
                : document.DocLanguageCustom
            }).ToList();

            return documentsReadDto;
        }


        public async Task<OneOf<List<ItemInServicesDto>, Response>> RetrieveEntityServiceWithDocument(Guid id)
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());
            var documentEntityId = await _entityDocumentsUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == id, i => i.EntityId);
            if (documentEntityId != entityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var result = await _genericService.CheckRecordExist(_entityDocumentsUnitOfWork, e => e.Id == id, null, false);
            if (result is not null)
                return result;
            var entityServices = await _servicesUnitOfWork.ReadRecordsByExpressionAsync(s => s.EntityId == entityId);
            var documentsInServices = new List<ItemInServicesDto>();
            if (entityServices is not null)
            {
                foreach (var entityService in entityServices)
                {
                    if (entityService.ServiceJson.Contains(id.ToString()))
                    {
                        var documentsInService = new ItemInServicesDto();
                        documentsInService.Name = entityService.Name;
                        documentsInService.Id = entityService.Id;
                        documentsInService.IsTemplate = entityService.IsTemplate;
                        documentsInServices.Add(documentsInService);
                    }
                }
            }
            if (documentsInServices.Count > 0)
                return documentsInServices;
            return await _genericService.CreateResponse(ResponseMessages.Success, ResponseMessages.Deleted(ResponseMessages.EntityDocuments));
        }

        public async Task<OneOf<ZippedFileDownloadDto, Response>> DownloadOrderDocuments(Guid orderId)
        {
            var tokenEntityId = Guid.Parse(_currentUser.GetEntityId());
            var authRec = await _ordersUnitOfWork
                .IsRecordExistByExpressionAsync(o => o.Id == orderId && o.OrderedEntityId == tokenEntityId);
            if (!authRec)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, ResponseMessages.UnAuthorized);

            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, e => e.Id == orderId, null, false);
            if (result is not null)
                return result;
            var documentsFileIds = await _orderDocumentsUnitOfWork.GetSelectedColumnsByConditionToListAsync(od => od.OrderId == orderId, od => od.EntityDocument.DocumentId);

            if (documentsFileIds is not null)
            {
                if (documentsFileIds.Count > 0)
                {
                    var resultFile = await _fileService.DownloadFilesByIds(documentsFileIds);
                    if (resultFile.IsT1)
                        return resultFile.AsT1;

                    return resultFile.AsT0;
                }
            }
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ThereIsNoOrderDocuments);
        }

        public async Task<OneOf<FileDownloadDto, Response>> DownloadDocumentById(Guid id)
        {
            var documentsFileId = await _entityDocumentsUnitOfWork.GetSelectedColumnsByCondition(ed => ed.Id == id, ed => ed.DocumentId);

            if (documentsFileId != Guid.Empty)
            {
                var resultFile = await _fileService.DownloadFileById(documentsFileId);
                if (resultFile.IsT1)
                    return resultFile.AsT1;

                return resultFile.AsT0;
            }
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ThereIsNoOrderDocuments);
        }

        public async Task<OneOf<ZippedFileDownloadDto, Response>> PatientDownloadOrderDocuments(Guid orderId)
        {
            var result = await _genericService.CheckRecordExist(_ordersUnitOfWork, e => e.Id == orderId, null, false);
            if (result is not null)
                return result;
            var documentsFileIds = await _orderDocumentsUnitOfWork.GetSelectedColumnsByConditionToListAsync(od => od.OrderId == orderId, od => od.EntityDocument.DocumentId);

            if (documentsFileIds is not null)
            {
                if (documentsFileIds.Count > 0)
                {
                    var resultFile = await _fileService.DownloadFilesByIds(documentsFileIds);
                    if (resultFile.IsT1)
                        return resultFile.AsT1;

                    return resultFile.AsT0;
                }
            }
            return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.ThereIsNoOrderDocuments);
        }

        public async Task<OneOf<List<EntityDocumentsForReadDto>, Response>> GetOrderDocumentsDetailsForEmail(Guid orderId)
        {
            var baseUrl = _configuration.GetSection("BaseUrl").Value;

            var documents = await _orderDocumentsUnitOfWork
                .GetSelectedColumnsByConditionToListAsync(od => od.OrderId == orderId, od => od.EntityDocument);

            var documentsReadDto = documents.Select(document => new EntityDocumentsForReadDto
            {
                Id = document.Id,
                DocumentTitle = document.DocumentTitle,
                DocumentDescription = document.ExternalDescription,
                DocumentUrl = $"{Routes.DownloadOrderDocument(_webHostEnvironment)}/{document.Id}"
            }).ToList();

            return documentsReadDto;
        }


        public async Task<OneOf<List<EntityDocumentsForReadDto>, Response>> GetOrderDocumentsDetails(Guid orderId)
        {
            var entityId = Guid.Parse(_currentUser.GetEntityId());
            var orderedEntityId = await _ordersUnitOfWork.GetSelectedColumnsByCondition(o => o.Id == orderId, o => o.OrderedEntityId);
            if (orderedEntityId != entityId)
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var documents = await _orderDocumentsUnitOfWork.GetSelectedColumnsByConditionToListAsync(od => od.OrderId == orderId, od => od.EntityDocument);
            var documentsReadDto = new List<EntityDocumentsForReadDto>();

            var docLanguageIds = documents
                .Where(d => d.DocLanguageId != null)
                .Select(d => d.DocLanguageId.Value)
                .Distinct()
                .ToList();

            var languages = await _languagesUnitOfWork.ReadRecordsByExpressionAsync(l => docLanguageIds.Contains(l.Id));
            var languageDict = languages.ToDictionary(l => l.Id, l => l.Name);

            foreach (var document in documents)
            {
                var documentReadDto = new EntityDocumentsForReadDto
                {
                    Id = document.Id,
                    DocumentTitle = document.DocumentTitle,
                    DocumentDescription = document.ExternalDescription,
                    DocLanguageId = document.DocLanguageId,
                    Language = document.DocLanguageId != null && languageDict.ContainsKey(document.DocLanguageId.Value)
                    ? languageDict[document.DocLanguageId.Value]
                    : document.DocLanguageCustom
                };
                documentsReadDto.Add(documentReadDto);
            }

            return documentsReadDto;
        }

        public async Task<OneOf<EntityDocumentsForReadDto, Response>> EditEntityDocuments(Guid id, EntityDocumentsForUpdateDto dto)
        {
            var documentEntityId = await _entityDocumentsUnitOfWork.GetSelectedColumnsByCondition(i => i.Id == id, i => i.EntityId);
            if (documentEntityId != Guid.Parse(_currentUser.GetEntityId()))
                return await _genericService.CreateResponse(ResponseMessages.UnAuthorized, null);

            var documentResult = await _genericService.GetRecordExist(_entityDocumentsUnitOfWork, e => e.Id == id);
            if (documentResult.IsT1) return documentResult.AsT1;
            var document = documentResult.AsT0;
            document.DocumentTitle = dto.DocumentTitle;
            document.InternalDescription = dto.InternalDescription;
            document.ExternalDescription = dto.ExternalDescription;
            document.DocLanguageId = dto.DocLanguageId;
            document.DocLanguageCustom = dto.DocLanguageCustom;
            if (dto?.Document?.FileDetails is not null)
            {
                var fileExtensionCheck = await CheckDocumentExtensions(dto.Document.FileDetails);
                if (fileExtensionCheck is not null) return fileExtensionCheck;

                var documentFileResult = await _fileService
                .UploadFileAsync(dto.Document, false);
                if (documentFileResult.IsT1)
                    return documentFileResult.AsT1;
                document.DocumentId = documentFileResult.AsT0.Id;
            }
            var updatedEntityDocuments = await _entityDocumentsUnitOfWork.UpdateAsync(document);
            var entityDocumentsDto = updatedEntityDocuments.Adapt<EntityDocumentsForReadDto>();
            return entityDocumentsDto;
        }

        public async Task<OneOf<List<EntityDocumentsForDetailedReadDto>, Response>> GetAllEntityDocuments(Guid entityId, SieveModel sieveModel)
        {
            var result = await _genericService.CheckRecordExist(_entityUnitOfWork, e => e.Id == entityId && !e.IsHidden, null, false);
            if (result is not null)
                return result;
            var entityDocuments = await _entityDocumentsUnitOfWork.GetAllEntityDocuments(entityId, sieveModel);
            return entityDocuments;
        }

        private async Task<Response> CheckDocumentExtensions(IFormFile fileData)
        {
            if (fileData == null)
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidFile);

            var fileExtension = fileData.ContentType;
            var allowedExtensions = new[] {
              "application/pdf",
              "application/msword",
              "application/vnd.openxmlformats-officedocument.wordprocessingml.document"
            };

            if (!allowedExtensions.Contains(fileExtension))
                return await _genericService.CreateResponse(ResponseMessages.Error, ResponseMessages.InvalidExtension);

            return null;
        }
    }
}