using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApplication2.Filter
{
    public class Logactivefilter : IActionFilter, IAsyncActionFilter
    {
        private readonly ILogger<Logactivefilter> logger;

        public Logactivefilter(ILogger<Logactivefilter> logger)
        {
            this.logger = logger;
        }
        void IActionFilter.OnActionExecuted(ActionExecutedContext context)
        {
            logger.LogInformation(context.Controller.ToString(),context.Result);
        }

        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {
            logger.LogInformation(context.ActionDescriptor.Id, context.Result);
        }

        async Task IAsyncActionFilter.OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
             await next();
        }
    }
}
