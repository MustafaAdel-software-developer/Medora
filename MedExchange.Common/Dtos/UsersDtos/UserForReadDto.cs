namespace MedExchange.Common.Dtos.UsersDtos
{
    public record UserForReadDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Suffix { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; }
        public Gender Gender { get; set; }
        public string Email { get; set; }
        public string UserImage { get; set; }
        public bool IsNewEmail { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
    }
}