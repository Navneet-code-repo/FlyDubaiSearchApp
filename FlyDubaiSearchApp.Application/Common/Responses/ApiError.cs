using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlyDubaiSearchApp.Application.Common.Responses
{
    public class ApiError
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public List<ValidationError> ValidationErrors { get; set; }
        public ApiError(string message)
        {
            this.Message = message;
        }
        public ApiError(string message, List<ValidationError> validationErrors)
        {
            this.Message = message;
            this.ValidationErrors = validationErrors;
        }
    }
}
