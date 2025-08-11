using FlyDubaiSearchApp.Application.Common.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
