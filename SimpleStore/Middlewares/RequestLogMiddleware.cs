using Microsoft.VisualBasic;
using SimpleStore.Application.Interfaces;
using SimpleStore.Core.Entities;
using SimpleStore.Core.Interfaces;
using System.Security.Claims;
using System.Text;

namespace SimpleStore.Middlewares {
    public class RequestLogMiddleware : IMiddleware {

        private readonly IUnitOfWork _unitOfWork;

        public RequestLogMiddleware(IUnitOfWork unitOfWork) {
            _unitOfWork = unitOfWork;
        }

        public async Task InvokeAsync(HttpContext context, RequestDelegate next) {
            string jwtToken = "";
            RequestLog newLog = new RequestLog() {
                UserId = null,
                RequestBody = null,
                ResponseBody = null,
                Endpoint = context.Request.Path,
                RequestType = context.Request.Method,
                ProcessingTimeMS = 0
            };

            if (context.Request.Path.StartsWithSegments("/swagger") ||
            context.Request.Path.StartsWithSegments("/health") ||
            context.Request.Path.StartsWithSegments($"/api/request-logs")) {
                await next(context);
                return;
            }


            var startTime = DateTime.UtcNow;

            if (context.Request.Method == HttpMethods.Post ||
                context.Request.Method == HttpMethods.Put ||
                context.Request.Method == HttpMethods.Patch) {
                context.Request.EnableBuffering();
                using (var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true)) {
                    newLog.RequestBody = await reader.ReadToEndAsync();
                    context.Request.Body.Position = 0;
                }
            }

            var originalBodyStream = context.Response.Body;

            using (var responseBody = new MemoryStream()) {
                context.Response.Body = responseBody;

                await next(context);

                newLog.ProcessingTimeMS = (int)(DateTime.UtcNow - startTime).TotalMilliseconds;
                newLog.RequestHeaders = GetHeadersAsString(context.Request.Headers);
                newLog.ResponseHeaders = GetHeadersAsString(context.Response.Headers);
                newLog.StatusCode = context.Response.StatusCode;
           
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                newLog.ResponseBody = await new StreamReader(context.Response.Body).ReadToEndAsync();
                context.Response.Body.Seek(0, SeekOrigin.Begin);

                await responseBody.CopyToAsync(originalBodyStream);

                var userIdClaim = context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int parsedUserId)) {
                    newLog.UserId = parsedUserId;
                }
            }


            await _unitOfWork.RequestLogs.AddRequestLogAsync(newLog);
            await _unitOfWork.SaveChangesAsync();
        }


        private string GetHeadersAsString(IHeaderDictionary headers) {
            var stringBuilder = new StringBuilder();
            foreach (var header in headers) {
                stringBuilder.AppendLine($"{header.Key}: {header.Value}");
            }
            return stringBuilder.ToString();
        }
    }
}
