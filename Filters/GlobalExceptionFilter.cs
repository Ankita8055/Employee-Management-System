using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EmployeeManagementSystem.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError(context.Exception, "Unhandled exception occurred.");

            if (context.Exception is InvalidLeaveDateException || context.Exception is UnauthorizedLeaveActionException)
            {
                // Domain logic error - Bad Request often, or just view with error
                // For MVC, usually stay on page or show Error view.
                // If expected domain error, maybe show in View.
            }

            // If it's an AJAX request or API, return JSON
            if (IsAjaxRequest(context.HttpContext.Request) || context.HttpContext.Request.Path.StartsWithSegments("/api"))
            {
                 var statusCode = 500;
                 if (context.Exception is InvalidLeaveDateException) statusCode = 400;
                 if (context.Exception is UnauthorizedLeaveActionException) statusCode = 403;
                 if (context.Exception is EmployeeNotFoundException) statusCode = 404;

                 context.Result = new ObjectResult(new { error = context.Exception.Message })
                 {
                     StatusCode = statusCode
                 };
                 context.ExceptionHandled = true;
            }
            else
            {
                // Full page error
                // We can redirect to an Error controller
                var result = new ViewResult { ViewName = "Error" };
                // Pass exception info?
                result.ViewData.Model = new { Message = context.Exception.Message }; // Simplified
                context.Result = result;
                context.ExceptionHandled = true;
            }
        }

        private bool IsAjaxRequest(HttpRequest request)
        {
            return request.Headers["X-Requested-With"] == "XMLHttpRequest";
        }
    }
}
