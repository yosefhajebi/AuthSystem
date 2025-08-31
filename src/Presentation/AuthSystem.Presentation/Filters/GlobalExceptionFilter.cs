using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        var response = new
        {
            Message = context.Exception.Message,
            StackTrace = context.Exception.StackTrace
        };

        context.Result = new JsonResult(response)
        {
            StatusCode = 500
        };
    }
}
