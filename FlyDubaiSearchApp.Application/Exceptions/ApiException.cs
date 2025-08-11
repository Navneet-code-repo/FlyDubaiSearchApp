using FlyDubaiSearchApp.Application.Common.Responses;

namespace FlyDubaiSearchApp.Application.Exceptions
{
    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public string ErrorCode { get; }
        public List<ValidationError> ValidationErrors { get; }

        public ApiException(int statusCode, string message, string errorCode = null, List<ValidationError> validationErrors = null)
            : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
            ValidationErrors = validationErrors;
        }
    }

}
