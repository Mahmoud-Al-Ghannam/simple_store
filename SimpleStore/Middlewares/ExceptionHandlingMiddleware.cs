
using SimpleStore.Application.Common.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Text;

namespace SimpleStore.Middlewares {
    public class ExceptionHandlingMiddleware : IMiddleware {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next) {
            string? errorMessage = null;

            try {
                await next.Invoke(context);
            }
            catch (NotFoundEntityException ex) {
                errorMessage = ex.Message;
                context.Response.StatusCode = StatusCodes.Status404NotFound;
            }
            catch (BadRequestException ex) {
                errorMessage = ex.Message;
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
            }
            catch (FluentValidation.ValidationException ex) {
                errorMessage = ex.Message;
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
            }
            catch (UnauthorizedAccessException ex) {
                errorMessage = ex.Message;
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            }
            catch (ForbiddenAccessException ex) {
                errorMessage = ex.Message;
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
            }
            catch (Exception ex) {
                errorMessage = ex.Message;
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            }


            if (errorMessage != null) {
                context.Response.ContentType = "application/text";
                context.Response.ContentLength = Encoding.UTF8.GetBytes(errorMessage).Length;
                await context.Response.WriteAsync(errorMessage);
            }
        }
    }
}
