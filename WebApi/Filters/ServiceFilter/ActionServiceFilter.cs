using WebApi.Filters.ServiceFilter;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Filters.ServiceFilter;

public class ActionServiceFilter : IActionFilter
{
    private readonly ILogger<ActionServiceFilter> _logger;

    public ActionServiceFilter(ILogger<ActionServiceFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _logger.LogInformation("ActionService Filter ActionExecutingContext Method Called");
        //context.Result = new UnauthorizedResult();
    }

   public void OnActionExecuted(ActionExecutedContext context)
    {
        _logger.LogInformation("ActionService Filter ActionExecutedContext Method Called");
    }
}
