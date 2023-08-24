using Microsoft.IdentityModel.Tokens;

namespace MedExchange.Common.Helpers
{
    public static class Formatter
    {
        public static string SpaceSeparetedListToString(params string?[] items)
        {
            return string.Join(" ", items.Where(item => !string.IsNullOrEmpty(item)));
        }
        public static string CommaSeparetedListToString(params string?[] items)
        {
            return string.Join(", ", items.Where(item => !string.IsNullOrEmpty(item)));
        }
        public static string CommaSeparetedListToString(IEnumerable<long> items)
        {
            return string.Join(", ", items);
        }
        public static string Address(string lineOne, string? lineTwo, string state, string city, string zipcode)
        {
            var validatedLineTwo = string.IsNullOrEmpty(lineTwo) ? "" : $"{lineTwo}, ";
            var validatedCity = CapitalizeFirstLetter(city);
            var validatedState = CapitalizeFirstLetter(state);

            return $"{lineOne}, {validatedLineTwo}{validatedCity}, {validatedState} {zipcode}";
        }
        // TODO:Add Name Formatter
        private static string CapitalizeFirstLetter(string value)
        {
            return string.IsNullOrEmpty(value) ? value : char.ToUpper(value[0]) + value[1..];
        }
    }
}