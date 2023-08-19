namespace MedExchange.Common.Identity.Authentication.Dtos.Register
{
    /// <summary>
    /// Data transfer object (DTO) for user registration.
    /// </summary>
    public record RegisterDto : BaseDto
    {
        /// <summary>
        /// Gets or sets the first name of the user.
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the middle name of the user (optional).
        /// </summary>
        public string? MiddleName { get; set; }

        /// <summary>
        /// Gets or sets the last name of the user.
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// Gets or sets the username of the user (hidden with JSON ignore attribute).
        /// </summary>
        [JsonIgnore]
        public string UserName { get; set; }

        /// <summary>
        /// Gets or sets the email address of the user.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the phone number of the user.
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// Gets or sets the suffix for the user's name.
        /// </summary>
        public string? Suffix { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether the user's email is confirmed (default is false, hidden with JSON ignore attribute).
        /// </summary>
        [JsonIgnore]
        public bool EmailConfirmed { get; set; } = false;

        /// <summary>
        /// Gets or sets the date of birth of the user.
        /// </summary>
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Gets or sets the gender of the user.
        /// </summary>
        public Gender Gender { get; set; }

        /// <summary>
        /// Gets or sets the password for the user.
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// Gets or sets the password confirmation for user registration.
        /// </summary>
        public string ConfirmPassword { get; set; }
        
        /// <summary>
        /// Gets or sets the middle name of the user (optional).
        /// </summary>
        
        public string? RegistrationCode { get; set; }
        /// <summary>
        /// Check if the user wants to receive notification sms or not.
        /// </summary>
        public bool ReceiveSmsMessages { get; set; }
        [JsonIgnore]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
    }
}