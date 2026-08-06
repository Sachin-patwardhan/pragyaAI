using PragyaAI.Api.Extensions;
using PragyaAI.Application.Extensions;
using PragyaAI.Persistence.DependencyInjection;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "PragyaAI API",
        Version = "v1",
        Description = "Enterprise AI Platform API"
    });

    var xmlFile =
        $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";

    var xmlPath =
        Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddApplication();

builder.Services.AddPersistence(builder.Configuration);

var app = builder.Build();

app.UsePragyaExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.DocumentTitle = "PragyaAI API";

        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "PragyaAI API v1");

        options.RoutePrefix = "swagger";

        options.DisplayRequestDuration();
        options.EnableDeepLinking();
        options.EnableFilter();
    });
}

// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();