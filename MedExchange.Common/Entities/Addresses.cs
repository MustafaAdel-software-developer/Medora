namespace MedExchange.Common.Entities
{
    public class Addresses : BaseEntity
    {
        public string LineOne { get; set; }
        public string? LineTwo { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }

        // Override ToString to handle multiple formats
        public string ToString(string format = "inline-usa")
        {
            StringBuilder formattedAddress = new StringBuilder();

            if (format == "inline-usa")
            {
                // Build inline-usa format: <first line>{ <second line>} <city>, <state> <zip>
                formattedAddress.Append(LineOne);

                if (!string.IsNullOrWhiteSpace(LineTwo))
                {
                    formattedAddress.Append($", {LineTwo}");
                }

                formattedAddress.Append($", {City}, {State} {ZipCode}");
            }
            else if (format == "multiline-usa")
            {
                // Build multiline-usa format:
                // <first line>
                // {<second line>}
                // <city>, <state> <zip>
                formattedAddress.AppendLine(LineOne);

                if (!string.IsNullOrWhiteSpace(LineTwo))
                {
                    formattedAddress.AppendLine(LineTwo);
                }

                formattedAddress.AppendLine($"{City}, {State} {ZipCode}");
            }

            return formattedAddress.ToString();
        }
    }
}