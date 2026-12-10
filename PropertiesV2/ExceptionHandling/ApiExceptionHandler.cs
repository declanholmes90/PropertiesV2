using Microsoft.AspNetCore.Diagnostics;
using System.ComponentModel.DataAnnotations;

namespace PropertiesV2.API.ExceptionHandling
{
    public class ApiExceptionHandler : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            (int Status, string Title) result = exception switch
            {
                ValidationException => (400, "Bad Request"),
                KeyNotFoundException => (404, "Not Found"),
                _ => (500, "Internal Server Error")
            };

            httpContext.Response.StatusCode = result.Status;
            await httpContext.Response.WriteAsJsonAsync(new { error = result.Title, message = exception.Message }, cancellationToken: cancellationToken);
            return true;
        }
    }
}
