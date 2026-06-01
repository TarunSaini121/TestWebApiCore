using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TestWebApiCore;

var builder = WebApplication.CreateBuilder(args);
                               
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<AppplicationDbContext>(option => option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnectionString")));
builder.Services.AddSwaggerGen();

var app = builder.Build();



//// Configure the HTTP request pipeline.nz
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//}

//app.UseHttpsRedirection();

//app.UseAuthorization();

//app.MapControllers();

app.Map("/testmap", (appBuilder) =>
{
    appBuilder.Use(async (context, next) =>
    {
        await context.Response.WriteAsync("Middleware for /testmap\n");
        await next();
    });
});


// Inline middleware example
app.Use(async (context, next) =>
{
    // Logic BEFORE the next middleware runs
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");

    await next(); // Call the next middleware in the pipeline

    // Logic AFTER the next middleware runs
    Console.WriteLine($"Response Status: {context.Response.StatusCode}");
});

app.Use(async (context, next) =>
{
    Console.WriteLine("Middle ware 2 start");
    await next();
    Console.WriteLine("Middle ware 2 end");
});


app.UseMiddleware<MiddlewareTest>();


app.Run(async (context) =>
{
    Console.WriteLine("PipelIne Ended");
});

