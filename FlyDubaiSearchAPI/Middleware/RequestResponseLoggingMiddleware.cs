using Serilog;
using System.Text;

namespace FlyDubaiSearchApp.API.Middleware
{

    


        public class RequestResponseLoggingMiddleware
        {
            private readonly RequestDelegate _next;

            public RequestResponseLoggingMiddleware(RequestDelegate next)
            {
                _next = next;
            }

        public async Task Invoke(HttpContext context)
        {
            var request = context.Request;

            if (request.Path.Value?.ToLower().Contains("/auth") == true)
            {
                await _next(context);
                return;
            }

            request.EnableBuffering();
            var requestBody = await ReadRequestBodyAsync(request);

            Log.Information("Incoming Request: {@Request}", new
            {
                Method = request.Method,
                Path = request.Path,
                Body = requestBody
            });

            var originalBodyStream = context.Response.Body;
            using var responseBodyStream = new MemoryStream();
            context.Response.Body = responseBodyStream;

            try
            {
                await _next(context); // Call next middleware

                responseBodyStream.Seek(0, SeekOrigin.Begin);
                var responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();

                Log.Information("Outgoing Response: {@Response}", new
                {
                    StatusCode = context.Response.StatusCode,
                    Body = responseBody
                });

                responseBodyStream.Seek(0, SeekOrigin.Begin);
                await responseBodyStream.CopyToAsync(originalBodyStream);
            }
            catch (Exception ex)
            {
                // Restore original stream before throwing
                context.Response.Body = originalBodyStream;
                throw;
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }


        private async Task<string> ReadRequestBodyAsync(HttpRequest request)
            {
                request.Body.Seek(0, SeekOrigin.Begin);
                using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                request.Body.Seek(0, SeekOrigin.Begin); // Reset for downstream
                return body;
            }

            private async Task<string> ReadResponseBodyAsync(HttpResponse response)
            {
                response.Body.Seek(0, SeekOrigin.Begin);
                using var reader = new StreamReader(response.Body, Encoding.UTF8);
                var body = await reader.ReadToEndAsync();
                response.Body.Seek(0, SeekOrigin.Begin); // Reset for downstream
                return body;
            }
        }
    }
