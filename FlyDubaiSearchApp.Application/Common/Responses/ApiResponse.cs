using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace FlyDubaiSearchApp.Application.Common.Responses
{
        public class ApiResponse
        {
            [DataMember]
            public int StatusCode { get; set; }

            [DataMember]
            public string Message { get; set; }

            [DataMember]
            public object ? ResponseException { get; set; }

            [DataMember]
            public object ? Result { get; set; }

            [JsonConstructor]
            public ApiResponse(string message, object result, int statusCode = 200)
            {
                this.StatusCode = statusCode;
                this.Message = message;
                this.Result = result;
                this.ResponseException = null;
            }
            public ApiResponse(int statusCode, ApiError apiError)
            {
                this.StatusCode = statusCode;
                this.Message = "Fail";
                this.Result = null;
                this.ResponseException = apiError;
            }
        }
    }
