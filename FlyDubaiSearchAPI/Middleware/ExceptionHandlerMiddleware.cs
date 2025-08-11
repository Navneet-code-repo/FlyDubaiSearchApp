using FlyDubaiSearchApp.Application.Common.Responses;
using FlyDubaiSearchApp.Application.Exceptions;
using Newtonsoft.Json;
using Serilog;

namespace FlyDubaiSearchApp.API.Middleware
{
    public class ExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        public ExceptionHandlerMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ApiException ex)
            {
                Log.Error(ex, "Handled API exception");
                await WriteResponseAsync(context, ex.StatusCode, new ApiError(ex.Message)
                {
                    Code = ex.ErrorCode ?? ex.StatusCode.ToString(),
                    Message = ex.Message,
                    ValidationErrors = ex.ValidationErrors
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Unhandled exception");
                await WriteResponseAsync(context, 500, new ApiError(ex.Message)
                {
                    Code = "ServerError",
                    Message = "An unexpected error occurred."
                });
            }
        }

        private Task WriteResponseAsync(HttpContext context, int statusCode, ApiError error)
        {
            var response = new ApiResponse(statusCode, error);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;
            return context.Response.WriteAsync(JsonConvert.SerializeObject(response));
        }
    }



}
