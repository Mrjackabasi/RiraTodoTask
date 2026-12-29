using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace RiraTodoApi.Middleware
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler>logger):IExceptionHandler
    {
public  async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            logger.LogError(exception, "An unhandled exception occurred while processing {Path}", httpContext.Request.Path);
            var problemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title="Internal Server Error",
                Detail = "خطای غیر منتظره ای در سرور رخ داد ، لطفا دوباره تلاش کنید ."
            };

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
            return true;
        }
    }
}
