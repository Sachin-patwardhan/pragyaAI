using MudBlazor.Services;
using PragyaAI.Application.Extensions;
using PragyaAI.Infrastructure.Extensions;
using PragyaAI.Persistence.DependencyInjection;
using PragyaAI.Web.Components;
using PragyaAI.Web.State;

namespace PragyaAI.Web;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        builder.Services.AddApplication();

        builder.Services.AddInfrastructure(builder.Configuration);

        builder.Services.AddPersistence(builder.Configuration);
        builder.Services.AddMudServices();
        builder.Services.AddScoped<LayoutState>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute(
            "/not-found",
            createScopeForStatusCodePages: true);

        app.UseHttpsRedirection();

        app.UseAntiforgery();

        app.MapStaticAssets();

        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.Run();
    }
}