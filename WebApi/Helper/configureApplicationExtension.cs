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

namespace WebApi.Helper
{
    public static class configureApplicationExtension
    {
        public static void configureAppExtenstion( this WebApplication app, WebApplicationBuilder builder)
        {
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

            app.Map("/testmap", helloApp =>
            {
                helloApp.Run(async (context) =>
                {
                    await context.Response.WriteAsync("Hello from /testmap endpoint!");

                });
            });
            app.UseStaticFiles();
            // 2. Serve files from a custom folder "MyAssets" outside of wwwroot
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(
                    Path.Combine(builder.Environment.ContentRootPath, "MyAssets")),
                RequestPath = "/files",
                OnPrepareResponse = ctx =>
                {
                    // Example: Cache files for 1 hour
                    ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=3600");
                }
            });
            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();



            app.Run();
        }
    }
}
