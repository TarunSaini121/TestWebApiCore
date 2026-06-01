using Microsoft.Extensions.FileProviders;
using Services;
using Services.Contract;
using WebApi.Models;
using Serilog;
using Serilog.AspNetCore;
using WebApi.Filters;
using WebApi.Filters.ServiceFilter;
using WebApi.Filters.FactoryFilter;
using WebApi.Filters.FactoryFilter;

namespace WebApi.Helper
{
    public static class ConfigureServiceExtension
    {
        public static IServiceCollection configureService(this IServiceCollection services)
        {
            // Add services to the container.
            services.AddScoped<ActionServiceFilter>();
            //services.AddScoped<FactoryFilter>();

            services.AddControllers().AddXmlSerializerFormatters();
            services.AddTransient<ICity, CityService>();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddHttpClient();
            return services;
        }
    }
}
