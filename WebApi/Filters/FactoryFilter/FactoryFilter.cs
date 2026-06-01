using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace WebApi.Filters.FactoryFilter;

public class FactoryFilter : Attribute, IFilterFactory 
{
    private readonly int _order;

    public FactoryFilter(int order)
    {
        _order = order;
    }
    public bool IsReusable => false;
    public IFilterMetadata CreateInstance(IServiceProvider serviceProvider)
    {
        var loggerService = serviceProvider.GetService<ILogger<ActionFilter>>();
        return new ActionFilter(loggerService, _order);
    }
}
