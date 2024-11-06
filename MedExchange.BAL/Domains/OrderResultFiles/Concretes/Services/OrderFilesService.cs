namespace MedExchange.BAL.Domains.OrderResultFiles.Concretes.Services
{
    public class OrderFilesService : IOrderFilesService
    {
        private readonly IOrderFilesUnitOfWork _orderFilesUnitOfWork;
        private readonly IFileService _fileService;
        private readonly IEncryptionService _encryptionService;
        private readonly IGenericService _genericService;
        private readonly IPaymentProcessingUnitOfWork _paymentProcessingUnitOfWork;
        private readonly IPatientsUnitOfWork _patientsUnitOfWork;
        private readonly ICurrentUser _currentUser;
        public OrderFilesService(IEncryptionService encryptionService, IOrderFilesUnitOfWork orderFilesUnitOfWork,
            IFileService fileService, IGenericService genericService, IPatientsUnitOfWork patientsUnitOfWork,
            IPaymentProcessingUnitOfWork paymentProcessingUnitOfWork, ICurrentUser currentuser)
        {
            _encryptionService = encryptionService;
            _orderFilesUnitOfWork = orderFilesUnitOfWork;
            _fileService = fileService;
            _genericService = genericService;
            _patientsUnitOfWork = patientsUnitOfWork;
            _paymentProcessingUnitOfWork = paymentProcessingUnitOfWork;
            _currentUser = currentuser;
        }

        public async Task<OneOf<Guid, Response>> GenerateRemittanceAdviceDocument(Guid orderId)
        {
            var remitanceAdviceInitialDtoList = await _paymentProcessingUnitOfWork.GetTransactionsByExpressionAsync(p => orderId == p.OrderId && p.Type == PaymentProcessingLogTypes.Completed);

            var firstRemitanceAdiveOrder = remitanceAdviceInitialDtoList.First();

            var paymentReference = new PaymentReference
            {
                PaymentDate = DateTime.ParseExact(firstRemitanceAdiveOrder.CompletedTransactionDate?.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None),
                PaymentReferenceNumber = firstRemitanceAdiveOrder.TransactionId
            };

            var remittanceReference = new RemittanceReference
            {
                RemittanceAdviceNumber = firstRemitanceAdiveOrder.StripeTransactionIntentId,
                RemittanceAdviceGeneratedOn = DateTime.ParseExact(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm"), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
            };

            var remittanceTo = new RemittanceTo
            {
                Name = firstRemitanceAdiveOrder.EntityName,
                Address = Formatter.Address(firstRemitanceAdiveOrder.EntityPrincipalAddress.LineOne,
                firstRemitanceAdiveOrder.EntityPrincipalAddress.LineTwo,
                firstRemitanceAdiveOrder.EntityPrincipalAddress.City,
                firstRemitanceAdiveOrder.EntityPrincipalAddress.State,
                firstRemitanceAdiveOrder.EntityPrincipalAddress.ZipCode)
            };

            var remittanceToIdentifiers = new RemittanceToIdentifiers
            {
                EIN = firstRemitanceAdiveOrder.TaxId,
                NPI = firstRemitanceAdiveOrder.Npis.FirstOrDefault()
            };

            var entityCertificate = _encryptionService.ReadCertificate(firstRemitanceAdiveOrder.EntityId.ToString());

            var hashedPhoneNumbers = new HashSet<string>();
            var orderIdToHashedPhoneNumber = new Dictionary<Guid, string>();

            var decryptedPatientPhoneNumber = _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), firstRemitanceAdiveOrder.EncryptedPatientPhoneNumber);
            var hashedPhoneNumber = await _genericService.HashMd5Value(decryptedPatientPhoneNumber);
            orderIdToHashedPhoneNumber[firstRemitanceAdiveOrder.OrderId] = hashedPhoneNumber;
            hashedPhoneNumbers.Add(hashedPhoneNumber);

            var patientMrns = await _patientsUnitOfWork.GetSelectedColumnsByConditionToListAsync(p => hashedPhoneNumbers.Contains(p.PhoneNumber), p => new { p.MedicalRecordNumber, p.PhoneNumber });

            var decryptedPatientName = _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), firstRemitanceAdiveOrder.EncryptedPatientName);
            var firstName = decryptedPatientName[..decryptedPatientName.IndexOf(" ")];
            var lastName = decryptedPatientName[(decryptedPatientName.IndexOf(" ") + 1)..];
            var formattedPatientName = new NamingFormatter
            {
                FirstName = firstName,
                LastName = lastName,
                NamingFormatterType = "L,F"
            }.ToString();

            var encryptedPatientMrn = patientMrns.Where(mrn => mrn.PhoneNumber == orderIdToHashedPhoneNumber[firstRemitanceAdiveOrder.OrderId]).FirstOrDefault()?.MedicalRecordNumber;
            var decryptedMrn = !encryptedPatientMrn.IsNullOrEmpty() ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), encryptedPatientMrn) : string.Empty;
            var decryptedAccountNumber = !firstRemitanceAdiveOrder.AccountEncounterIdentifier.IsNullOrEmpty() ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), firstRemitanceAdiveOrder.AccountEncounterIdentifier) : string.Empty;
            var remitsPdfData = new RemittanceAdvicePdfDocumentDto
            {
                Id = firstRemitanceAdiveOrder.Id,
                RemittanceReference = remittanceReference,
                RemittanceTo = remittanceTo,
                RemittanceToIdentifiers = remittanceToIdentifiers,
                PaymentReference = paymentReference,
                RemittanceDetails = new RemittanceDetails
                {
                    MRN = decryptedMrn,
                    AccountNumber = decryptedAccountNumber,
                    PatientName = formattedPatientName,
                    InternalControlNumber = firstRemitanceAdiveOrder.OrderTrackingNumber,
                    TotalCharged = firstRemitanceAdiveOrder.ServiceCharge,
                    TotalAllowed = firstRemitanceAdiveOrder.ServiceCharge,
                    TotalPayment = firstRemitanceAdiveOrder.ServiceCharge
                },
                BillableItemDetails = firstRemitanceAdiveOrder.BillableItems.Select(bi => new BillableItemDetail
                {
                    PROC = bi.Hcpcs,
                    MOD1 = bi.Mod1,
                    MOD2 = bi.Mod2,
                    MOD3 = bi.Mod3,
                    MOD4 = bi.Mod4,
                    NOS = bi.Units,
                    Billed = bi.UnitPrice * bi.Units,
                    Allowed = bi.UnitPrice * bi.Units,
                    Paid = bi.UnitPrice * bi.Units
                }).ToList()
            };


            var pdfService = new Helpers.Pdf.Concretes.PdfService();

            var formFile = pdfService.GenereateRemitsPdf(remitsPdfData);

            var createdRemitsPdfFileDto = new FileUploadDto
            {
                FileDetails = formFile,
                FilePropertyName = FilePropertyName.RemittanceAdviceDocument,
                FileType = FileType.PDF,
            };

            // TODO: Close memory stream after file upload,
            var createdRemitsPdfFile = await _fileService.UploadFileAsync(createdRemitsPdfFileDto, false);

            if (createdRemitsPdfFile.IsT1)
                return createdRemitsPdfFile.AsT1;


            await _orderFilesUnitOfWork.CreateAsync(new OrderFiles
            {
                OrderId = firstRemitanceAdiveOrder.OrderId,
                FileId = _encryptionService.Encrypt(entityCertificate.GetRSAPublicKey(), createdRemitsPdfFile.AsT0.Id.ToString()),
                Type = OrderFilesTypes.RemittanceAdviceDocument,
            });

            return createdRemitsPdfFile.AsT0.Id;
        }
        public async Task<List<Attachment>> GenerateRemittanceAdviceDocuments(List<Guid> orderIds)
        {
            var remitanceAdviceInitialDtoList = await _paymentProcessingUnitOfWork.GetTransactionsByExpressionAsync(p => orderIds.Contains(p.OrderId) && p.Type == PaymentProcessingLogTypes.Completed);

            var firstRemitanceAdiveOrder = remitanceAdviceInitialDtoList.First();

            var paymentReference = new PaymentReference
            {
                PaymentDate = DateTime.ParseExact(firstRemitanceAdiveOrder.CompletedTransactionDate?.ToString("yyyy-MM-dd"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None),
                PaymentReferenceNumber = firstRemitanceAdiveOrder.TransactionId
            };

            var remittanceReference = new RemittanceReference
            {
                RemittanceAdviceNumber = firstRemitanceAdiveOrder.StripeTransactionIntentId,
                RemittanceAdviceGeneratedOn = DateTime.ParseExact(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm"), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)
            };

            var remittanceTo = new RemittanceTo
            {
                Name = firstRemitanceAdiveOrder.EntityName,
                Address = Formatter.Address(firstRemitanceAdiveOrder.EntityPrincipalAddress.LineOne,
                firstRemitanceAdiveOrder.EntityPrincipalAddress.LineTwo,
                firstRemitanceAdiveOrder.EntityPrincipalAddress.City,
                firstRemitanceAdiveOrder.EntityPrincipalAddress.State,
                firstRemitanceAdiveOrder.EntityPrincipalAddress.ZipCode)
            };

            var remittanceToIdentifiers = new RemittanceToIdentifiers
            {
                EIN = firstRemitanceAdiveOrder.TaxId,
                NPI = firstRemitanceAdiveOrder.Npis.FirstOrDefault()
            };

            var entityCertificate = _encryptionService.ReadCertificate(firstRemitanceAdiveOrder.EntityId.ToString());

            var hashedPhoneNumbers = new HashSet<string>();
            var orderIdToHashedPhoneNumber = new Dictionary<Guid, string>();

            foreach (var paymentProcess in remitanceAdviceInitialDtoList)
            {
                var decryptedPatientPhoneNumber = _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), paymentProcess.EncryptedPatientPhoneNumber);
                var hashedPhoneNumber = await _genericService.HashMd5Value(decryptedPatientPhoneNumber);
                orderIdToHashedPhoneNumber[paymentProcess.OrderId] = hashedPhoneNumber;
                hashedPhoneNumbers.Add(hashedPhoneNumber);
            }

            var patientMrns = await _patientsUnitOfWork.GetSelectedColumnsByConditionToListAsync(p => hashedPhoneNumbers.Contains(p.PhoneNumber), p => new { p.MedicalRecordNumber, p.PhoneNumber });

            var pdfService = new Helpers.Pdf.Concretes.PdfService();

            var uploadedFilesDetails = new List<Attachment>();
            var uplodedOrderFilesDetails = new List<OrderFiles>();

            foreach (var paymentProcess in remitanceAdviceInitialDtoList)
            {
                var decryptedPatientName = _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), paymentProcess.EncryptedPatientName);
                var firstName = decryptedPatientName[..decryptedPatientName.IndexOf(" ")];
                var lastName = decryptedPatientName[(decryptedPatientName.IndexOf(" ") + 1)..];
                var formattedPatientName = new NamingFormatter
                {
                    FirstName = firstName,
                    LastName = lastName,
                    NamingFormatterType = "L,F"
                }.ToString();

                var encryptedPatientMrn = patientMrns.Where(mrn => mrn.PhoneNumber == orderIdToHashedPhoneNumber[paymentProcess.OrderId]).FirstOrDefault()?.MedicalRecordNumber;
                var decryptedMrn = !encryptedPatientMrn.IsNullOrEmpty() ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), encryptedPatientMrn) : string.Empty;
                var decryptedAccountNumber = !paymentProcess.AccountEncounterIdentifier.IsNullOrEmpty() ? _encryptionService.Decrypt(entityCertificate.GetRSAPrivateKey(), paymentProcess.AccountEncounterIdentifier) : string.Empty;
                var remitsPdfData = new RemittanceAdvicePdfDocumentDto
                {
                    Id = firstRemitanceAdiveOrder.Id,
                    RemittanceReference = remittanceReference,
                    RemittanceTo = remittanceTo,
                    RemittanceToIdentifiers = remittanceToIdentifiers,
                    PaymentReference = paymentReference,
                    RemittanceDetails = new RemittanceDetails
                    {
                        MRN = decryptedMrn,
                        AccountNumber = decryptedAccountNumber,
                        PatientName = formattedPatientName,
                        InternalControlNumber = paymentProcess.OrderTrackingNumber,
                        TotalCharged = paymentProcess.ServiceCharge,
                        TotalAllowed = paymentProcess.ServiceCharge,
                        TotalPayment = paymentProcess.ServiceCharge
                    },
                    BillableItemDetails = paymentProcess.BillableItems.Select(bi => new BillableItemDetail
                    {
                        PROC = bi.Hcpcs,
                        MOD1 = bi.Mod1,
                        MOD2 = bi.Mod2,
                        MOD3 = bi.Mod3,
                        MOD4 = bi.Mod4,
                        NOS = bi.Units,
                        Billed = bi.UnitPrice * bi.Units,
                        Allowed = bi.UnitPrice * bi.Units,
                        Paid = bi.UnitPrice * bi.Units
                    }).ToList()
                };

                var formFile = pdfService.GenereateRemitsPdf(remitsPdfData);

                var createdRemitsPdfFileDto = new FileUploadDto
                {
                    FileDetails = formFile,
                    FilePropertyName = FilePropertyName.RemittanceAdviceDocument,
                    FileType = FileType.PDF,
                };

                // TODO: Close memory stream after file upload,
                // TODO: consider parallel uploads
                var createdRemitsPdfFile = await _fileService.UploadFileAsync(createdRemitsPdfFileDto, false);

                if (createdRemitsPdfFile.IsT0)
                {
                    uploadedFilesDetails.Add(new Attachment
                    {
                        FileName = createdRemitsPdfFile.AsT0.Name,
                        FilePath = createdRemitsPdfFile.AsT0.FilePath,
                        ContentType = "application/pdf"
                    });
                    uplodedOrderFilesDetails.Add(new OrderFiles
                    {
                        OrderId = firstRemitanceAdiveOrder.OrderId,
                        FileId = _encryptionService.Encrypt(entityCertificate.GetRSAPublicKey(), createdRemitsPdfFile.AsT0.Id.ToString()),
                        Type = OrderFilesTypes.RemittanceAdviceDocument,
                    });
                }
            }

            await _orderFilesUnitOfWork.AddRangeAsync(uplodedOrderFilesDetails);

            return uploadedFilesDetails;
        }
        public async Task<OneOf<FileDownloadDto, Response>> DownloadRemittanceAdviceDocumentByOrderId(Guid orderId)
        {
            var entityId = _currentUser.GetEntityId();
            var orderFileId = await _orderFilesUnitOfWork.GetSelectedColumnsByCondition(of =>
                of.OrderId == orderId && of.Type == OrderFilesTypes.RemittanceAdviceDocument,
                of => of.FileId
                );

            Guid decryptedFileId;

            if (orderFileId is null)
            {
                var result = await GenerateRemittanceAdviceDocument(orderId);

                if (result.IsT1)
                    return result.AsT1;

                decryptedFileId = result.AsT0;
            }
            else
            {
                var entitCertificate = _encryptionService.ReadCertificate(entityId);
                decryptedFileId = Guid.Parse(_encryptionService.Decrypt(entitCertificate.GetRSAPrivateKey(), orderFileId));
            }

            return await _fileService.DownloadFileById(decryptedFileId);
        }

    }
}
