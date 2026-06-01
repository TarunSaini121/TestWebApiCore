using Microsoft.Extensions.FileProviders;
using Services;
using Services.Contract;
using WebApi.Models;
using Serilog;
using Serilog.AspNetCore;
using WebApi.Filters;
using WebApi.Filters.ServiceFilter;
using WebApi.Filters.FactoryFilter;
using WebApi.Helper;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services,loggerConfiguration) =>
{
    loggerConfiguration.ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services);
});

builder.Services.configureService();
// Add services to the container.
builder.Services.AddScoped<ActionServiceFilter>();
//builder.Services.AddScoped<FactoryFilter>();

builder.Services.AddControllers().AddXmlSerializerFormatters();
builder.Services.AddTransient<ICity, CityService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
builder.Configuration.AddJsonFile("customAppsetting.json", optional: true, reloadOnChange: true);

builder.Services.Configure<Secret>(builder.Configuration.GetSection("Secret"));

builder.Host.ConfigureAppConfiguration((hostingContext, config) =>
{
    config.AddJsonFile("customSettings.json", optional: true, reloadOnChange: true);
});
var app = builder.Build();

app.configureAppExtenstion(builder);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.Use((context, next) =>
//{
//    context.Response.WriteAsync("Middle ware callled");
//    return next();

//});

//app.Map("/testmap", helloApp =>
//{
//     helloApp.Run(async (context) =>
//    {
//        await context.Response.WriteAsync("Hello from /testmap endpoint!");

//    });
//});
//app.UseStaticFiles();
//// 2. Serve files from a custom folder "MyAssets" outside of wwwroot
//app.UseStaticFiles(new StaticFileOptions
//{
//    FileProvider = new PhysicalFileProvider(
//        Path.Combine(builder.Environment.ContentRootPath, "MyAssets")),
//    RequestPath = "/files",
//    OnPrepareResponse = ctx =>
//    {
//        // Example: Cache files for 1 hour
//        ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=3600");
//    }
//});
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();



app.Run();