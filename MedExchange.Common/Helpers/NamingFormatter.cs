namespace MedExchange.Common.Helpers
{
    public class NamingFormatter
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string NamingFormatterType { get; set; }

        public override string ToString()
        {
            // Capitalize names
            FirstName = CapitalizeFirstLetter(FirstName);
            MiddleName = CapitalizeFirstLetter(MiddleName);
            LastName = CapitalizeFirstLetter(LastName);

            return NamingFormatterType switch
            {
                "FL" => $"{FirstName} {LastName}",

                "FmL" => string.IsNullOrEmpty(MiddleName)
                  ? $"{FirstName} {LastName}"
                  : $"{FirstName} {MiddleName} {LastName}",

                "FML" => string.IsNullOrEmpty(MiddleName)
                  ? throw new ArgumentException(ValidationMessages.FormatterShouldExist("Middle Name"))
                  : $"{FirstName} {MiddleName[..1]}. {LastName}",

                "L,F" => $"{LastName}, {FirstName}",

                "L,F m" => string.IsNullOrEmpty(MiddleName)
                  ? $"{LastName}, {FirstName}"
                  : $"{LastName}, {FirstName} {MiddleName}",

                "L,F M" => string.IsNullOrEmpty(MiddleName)
                  ? throw new ArgumentException(ValidationMessages.FormatterShouldExist("Middle Name"))
                  : $"{LastName}, {FirstName} {MiddleName[..1]}.",

                _ => throw new ArgumentException(ResponseMessages.InvalidFormatterKey)
            };
        }

        private static string CapitalizeFirstLetter(string value)
        {
            return string.IsNullOrEmpty(value) ? value : char.ToUpper(value[0]) + value[1..];
        }
    }
}