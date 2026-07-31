namespace Common.Helpers
{
    public static class ValidationMessages
    {
        public const string InvalidEmailAddress = "Invalid Email Address format.";
        public const string EmailAddress = "Email Address";
        public const string FirstName = "First Name";
        public const string MiddleName = "Middle Name";
        public const string LastName = "Last Name";
        public const string PhoneNumber = "Phone Number";
        public const string Suffix = "Suffix";
        public const string OrderStatus = "Order Status";
        public const string DateOfBirth = "Date Of Birth";
        public const string InvalidDateOfBirth = "Invalid Date of Birth.";
        public const string Gender = "Gender";
        public const string InvalidGender = "Invalid Gender.";
        public const string Name = "Name";
        public const string PatientNoticeEmail = "Patient Notice Email";
        public const string UserName = "User Name";
        public const string Password = "Password";
        public const string MustBeASCII = "Confidential Internal Note contains invalid characters. Only ASCII characters are allowed.";
        public const string MustbeValidTimeZone = "Must be a valid IANA timezone.";
        public const string DocumentFileId = "Document File Id";
        public const string DocumentTitle = "Document Title";
        public const string InternalDescription = "Internal Document Description";
        public const string ExternalDescription = "External Document Description";
        public const string OrderSummaryId = "Order Summary Id";
        public const string AssignedProviderId = "Assigned Provider Id";
        public const string NoteBody = "Note Body";
        public const string IsEnabled = "Is Enabled";
        public const string Fees = "Fees";
        public const string SelectedLocationsByRender = "Selected locations ids by render";
        public const string ChargeAmountDecimalPlaces = "Charge amount must have exactly two decimal places.";
        public const string OrderTrackingNumber = "Order Tracking Number";
        public const string DenialReason = "Denial Reason";
        public const string ServiceChargeCapacity = "Service Charge Capacity";
        public const string ScheduledDate = "Scheduled Date";
        public const string ResultFilesIds = "Result Files Ids";
        public const string ChargeAmount = "Charge Amount";
        public const string Hcpcs = "Hcpcs";
        public const string DefaultUnits = "Default Units";
        public const string ShortDescription = "Short Description";
        public const string AttributeTypeValue = "Attribute Type Value";
        public const string AttributeType = "Attribute Type";
        public const string PasswordMustBeAtLeast8CharactersLong = "Password must be at least 8 characters long.";
        public const string PasswordsDoNotMatch = "Passwords do not match.";
        public const string PinCodesDoNotMatch = "Pin codes do not match.";
        public const string EmailsDoNotMatch = "Emails do not match.";
        public const string ContainCharactersAndNumbers = "Password must contain both characters and numbers.";
        public const string EmailOrUserName = "Email Or User Name";
        public const string Token = "Token";
        public const string PasswordMustContainUpperCaseLetter = "Password must contain at least one uppercase letter.";
        public const string PasswordMustContainLowerCaseLetter = "Password must contain at least one lowercase letter.";
        public const string EntityPrincipalAddress = "Entity principal address";
        public const string EntityType = "Entity type";
        public const string TaxID = "Tax ID";
        public const string Address = "Address";
        public const string City = "City";
        public const string EntityId = "Entity ID";
        public const string ApplicationUserId = "User Id";
        public const string ModelType = "Model Type";
        public const string NPINumber = "NPI number";
        public const string LicenseNumber = "License Number";
        public const string IsPrimary = "Is Primary";
        public const string StateId = "State ID";
        public const string TaxonomyId = "Taxonomy ID";
        public const string RegisteredStateName = "Registered State Name";
        public const string IdentifierId = "Identifier Id";
        public const string Taxonomies = "Taxonomies";
        public const string Status = "Status";
        public const string StaffEmail = "Staff Email";
        public const string State = "State";
        public const string MessageOptions = "Message Options";
        public const string PleaseEnterAValidPhoneNumber = "Please enter a valid phone number.";
        public const string PleaseEnterAValidTaxId = "Please enter a valid Tax ID.";
        public const string PleaseEnterAValidNPI = "Please enter a valid NPI number.";
        public const string LineOne = "Line one";
        public const string ZipCode = "Zip code";
        public const string TechnicalSupportPhoneNumber = "Technical Support Phone Number";
        public const string TechnicalSupportEmail = "Technical Support Email";
        public const string IdentityImageId = "Identity Image Id";
        public const string SelfieImageId = "Selfie Image Id";
        public const string BankAccountNumber = "Bank account number";
        public const string InvalidAccountNumber = "Invalid account number.";
        public const string RoutingNumber = "Routing number";
        public const string InvalidRoutingNumber = "Invalid routing number.";
        public const string BankAccountNumberDoNotMatch = "Bank account number do not match.";
        public const string AccountOwnerName = "Account owner name";
        public const string BankName = "Bank name";
        public const string FileDetails = "File Details";
        public const string FileType = "File Type";
        public const string FilePropertyName = "File Property Name";
        public const string Provider = "Provider";
        public const string IdToken = "IdToken";
        public const string CardNumber = "Card Number";
        public const string CVV = "CVV";
        public const string CardHolderName = "Card Holder Name";
        public const string ExpiryMonth = "Expiration month";
        public const string ExpiryYear = "Expiration year";
        public const string FutureExpirationDate = "Enter a future date";
        public const string FavouritePracticeId = "Favourite Practice Id";
        public const string FavouritePracticeMatch = "can not add favourite practice for your practice";
        public const string LocationId = "LocationId";
        public const string ServiceId = "ServiceId";
        public const string Description = "Description";
        public const string CptCodeId = "Cpt Code Id";
        public const string FutureScheduledDate = "Scheduled date must be in the future.";
        public const string Question = "Question";
        public const string QuestionStatus = "Question status";
        public const string Role = "Role";
        public const string PaymentLink = "Payment Link";
        public const string Billables = "Billables";
        public const string PatientName = "Patient Name";
        public const string PatientPhoneNumber = "Patient Phone Number";
        public const string RemittanceAdviceNoticeEmail = "Remittance Advice Notice Email";
        public const string PatientEmail = "Patient Email";
        public const string FileSize = "Please select a file greater than 0 KB and less than 120 MB.";
        public const string InvalidExtension = "Invalid Extension";
        public const string Amount = "Amount";
        public const string GreaterThanZero = "Greater Than Zero";
        public const string InvalidUrl = "Invalid Url";
        public const string RedirectUrl = "Redirect Url";
        public const string StaffRole = "Staff Role";
        public const string ConfirmationCode = "Confirmation Code";
        public const string IdentityImageFile = "Identity Image";
        public const string SelfieImageFile = "Selfie Image";
        public const string CancelationResone = "Cancelation Resone";
        public const string CompletedTransactionDate = "The date must be within the past year and up to one week in the future.";
        public const string MinimumAge = "Minimum Age";
        public const string MaximumAge = "Maximum Age";

        public static string MatchesPattern(string fieldName)
        {
            return $"Enter a valid {fieldName}.";
        }

        public static string MaximumLength(int number)
        {
            return $"Maximum Length is {number.ToString()}";
        }

        public static string ValidAge(int number, string intended)
        {
            return $"{intended} must be At least {number.ToString()}";
        }

        public static string MinimumLength(int number)
        {
            return $"Minimum Length is {number.ToString()}";
        }

        public static string FormatterShouldExist(string intended)
        {
            return $"this formatter requires {intended} to be exist";
        }

        public static string Unique(string fieldName)
        {
            return $"{fieldName} already exists.";
        }

        public static string SpecialCharacters(string intended)
        {
            return $"{intended} should not contain special characters.";
        }

        public static string Required(string fieldName)
        {
            return $"{fieldName} is required.";
        }

        public static string NotNull(string fieldName)
        {
            return $"{fieldName} can not be null.";
        }
    }
}