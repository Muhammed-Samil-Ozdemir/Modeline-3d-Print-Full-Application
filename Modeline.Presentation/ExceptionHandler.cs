using Microsoft.AspNetCore.Diagnostics;
using Modeline.Presentation.Filters;
using TS.Result;

namespace Modeline.Presentation;

public sealed class ExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is ValidationExceptionEx validationException)
        {
            var errors = Result<string>.Failure(validationException.Errors.SelectMany(s => s.Value).ToList());
            await httpContext.Response.WriteAsJsonAsync(errors);
            return true;
        }
        var result = Result<string>.Failure(exception.Message);
        string message = exception.Message;
        await httpContext.Response.WriteAsJsonAsync(result);

        return true;
    }
}
