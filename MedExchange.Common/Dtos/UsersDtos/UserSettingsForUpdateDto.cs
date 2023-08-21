namespace MedExchange.Common.Dtos.UsersDtos
{
    public record UserSettingsForUpdateDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the updated first name of the user.
        /// </summary>
        public string FirstName { get; set; }
        /// <summary>
        /// Gets or sets the updated middle name of the user.
        /// </summary>
        public string? MiddleName { get; set; }
        /// <summary>
        /// Gets or sets the updated suffix of the user.
        /// </summary>
        public string? Suffix { get; set; }

        /// <summary>
        /// Gets or sets the updated last name of the user.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the updated email address of the user.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the updated phone number of the user.
        /// </summary>
        public string PhoneNumber { get; set; }
        /// <summary>
        /// Gets or sets the updated date of birth of the user.
        /// </summary>
        public DateTime DateOfBirth { get; set; }
        /// <summary>
        /// Gets or sets the updated gender of the user.
        /// </summary>
        public Gender Gender { get; set; }
        public FileUploadDto? UserImageFile { get; set; }
        /// <summary>
        /// Check if the user wants to receive notification sms or not.
        /// </summary>
        public bool? ReceiveSmsMessages { get; set; }
    }
}