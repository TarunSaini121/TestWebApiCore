using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApi.Filters.AttributeFilter;

public class ActionAttributeFilter : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        Console.WriteLine("Action Filter Attribute Executing Method called");
    }

    public override void OnActionExecuted(ActionExecutedContext context)
    {
        Console.WriteLine("Action Filter Attribute Executed Method called");
    }

}
