using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApi.Filters
{
    public class ActionFilter : IActionFilter
    {
        private readonly ILogger<ActionFilter> _logger;
        private readonly int _order;
        public ActionFilter(ILogger<ActionFilter> logger, int order)
        {
            _logger = logger;
            _order = order;
        }
        public void OnActionExecuting(ActionExecutingContext context)
        {
            _logger.LogInformation("IActionFilter ActionExecutingContext method called");
            _logger.LogInformation($"Order Parameter value {_order}");
            context.HttpContext.Response.StatusCode = StatusCodes.Status200OK;
        }


        public void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation("IActionFilter ActionExecutedContext method called");
        }

    }
}
