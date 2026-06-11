using Microsoft.EntityFrameworkCore;
using StockManagement.Components;
using StockManagement.Data;
using StockManagement.Repositories;
using StockManagement.Services;

namespace StockManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Logging.ClearProviders().AddConsole();

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddDbContextPool<StockManagementContext>(options =>
            {
                options.UseSqlite("Data Source=StockManagement.db", o =>
                {
                    o.MaxBatchSize(1000);
                    o.MinBatchSize(10);
                });
            });

            builder.Services.AddHttpClient();
            builder.Services.AddRepositories();
            builder.Services.AddBackgroundServices();
            builder.Services.AddServices();
            builder.Services.AddLocalization();
            builder.Services.AddLogging();

            builder.Services.AddSingleton(builder.Environment.ContentRootFileProvider);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.UseRequestLocalization(new RequestLocalizationOptions()
                .AddSupportedCultures(["en", "de"])
                .AddSupportedUICultures(["en", "de"]));

            app.MapStaticAssets();
            app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

            using (var scope = app.Services.CreateScope())
            {
                StockManagementContext context = scope.ServiceProvider.GetRequiredService<StockManagementContext>();
                context.Database.Migrate();
            }

            app.Run();
        }
    }
}
