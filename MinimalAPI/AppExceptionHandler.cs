using Microsoft.AspNetCore.Diagnostics;
using MinimalAPI.Models;

namespace MinimalAPI
{
    public class AppExceptionHandler : IExceptionHandler
    {
        async ValueTask<bool> IExceptionHandler.TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var responce = new ErrorResponse()
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                ExceptionMessage = exception.Message,
                Title = "Somthing went wrong"
            };

            await httpContext.Response.WriteAsJsonAsync(responce, cancellationToken);

            return true;
        }
    }
}
