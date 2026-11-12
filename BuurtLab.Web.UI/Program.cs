using BuurtLab.Web.Business.Services;
using BuurtLab.Web.Data.Interfaces;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.UI.Components;
using MudBlazor.Services;

internal class Program {
    private static void Main(string[] args) {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        builder.Services.AddMudServices();

        builder.Services.AddScoped(sp => new HttpClient {
            BaseAddress = new Uri("https://localhost:7224")

        });

        builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();
        //builder.Services.AddScoped<IBorrowerRepository, BorrowerRepository>();
        //builder.Services.AddScoped<IBorrowingRepository, BorrowingRepository>();

        builder.Services.AddScoped<IMaterialSevice, MaterialService>();
        //builder.Services.AddScoped<IBorrowerService, BorrowerService>();
        //builder.Services.AddScoped<IBorrowingService, BorrowingService>();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment()) {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseAntiforgery();

        app.MapStaticAssets();

        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.Run();
    }
}