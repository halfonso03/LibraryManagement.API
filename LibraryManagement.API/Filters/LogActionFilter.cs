using Microsoft.AspNetCore.Mvc.Filters;

namespace LibraryManagement.API.Filters
{
    public class LogActionFilter : IActionFilter
    {
        private readonly ILogger<LogActionFilter> _logger;

        public LogActionFilter(ILogger<LogActionFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation(
                "Executing action: {ActionName}", 
                context.ActionDescriptor.DisplayName);

            foreach (var argument in context.ActionArguments)
            {
                _logger.LogInformation(
                    "Argument: {ArgumentName} = {@ArgumentValue}",
                    argument.Key,
                    argument.Value);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            var actionName = context.ActionDescriptor.DisplayName;
            var statusCode = context.HttpContext.Response.StatusCode;

            _logger.LogInformation(
                "Executed action: {ActionName} with status code: {StatusCode}",
                actionName,
                statusCode);
        }
    }
}
