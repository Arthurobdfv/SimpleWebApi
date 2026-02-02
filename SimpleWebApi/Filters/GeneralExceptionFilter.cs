using Microsoft.AspNetCore.Mvc.Filters;

namespace SimpleWebApi.Filters
{
    public class GeneralExceptionFilter : ExceptionFilterAttribute
    {
        private readonly ILogger<GeneralExceptionFilter> _logger;

        public GeneralExceptionFilter(ILogger<GeneralExceptionFilter> logger)
        {
            _logger = logger;
        }

        public override void OnException(ExceptionContext context)
        {
            var response = ExceptionHandler.Handle(context.Exception);
            context.Result = new Microsoft.AspNetCore.Mvc.ObjectResult(response.MessageToReturn)
            {
                StatusCode = (int)response.StatusCode
            };
            _logger.LogError(response.ExceptionToLog.ToString());
        }
    }
}
