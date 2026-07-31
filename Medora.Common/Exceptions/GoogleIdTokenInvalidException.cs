namespace Medora.Common.Exceptions
{
    public class GoogleIdTokenInvalidException : CustomException
    {
        public GoogleIdTokenInvalidException(string message)
           : base(message, null, HttpStatusCode.InternalServerError)
        {
        }
    }
}