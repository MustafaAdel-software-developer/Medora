using System.ComponentModel;

namespace MedExchange.PL.Testing
{
    
    public class TimeInfoPlugin
    {
        [KernelFunction]
        [Description("Retrieves the current time in UTC.")]
        public string GetCurrentUtcTime() => DateTime.UtcNow.ToString("R");
    }

}
