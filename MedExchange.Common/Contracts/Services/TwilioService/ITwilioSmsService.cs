namespace MedExchange.Common.Contracts.Services.TwilioService
{
    public interface ITwilioSmsService
    {
        Task<OneOf<Response, string>> SendSms(SmsData smsData, string message, SmsReceiver smsReceiver);
        Task<OneOf<Response, MessagingResponse>> OptInOptOutTask(string from, string body);
        Task<Response> ChangeTwilioServiceStatus(TwilioStatus changeStatus);
        Task<TwilioStatus> CheckTwilioServiceStatus();
        string GetTwilioPhoneNumber();
    }
}