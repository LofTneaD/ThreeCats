using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;
using ThreeCats.Application;
using ThreeCats.Application.Options;
using ThreeCats.Infrastructure;
using ThreeCats.Infrastructure.Data;
using ThreeCats.Infrastructure.Identity;
using ThreeCats.Web.Components;
using ThreeCats.Web.ExceptionHandling;

namespace ThreeCats.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .CreateLogger();

            try
            {
                var builder = WebApplication.CreateBuilder(args);

                builder.Host.UseSerilog((context, services, configuration) =>
                    configuration
                        .ReadFrom.Configuration(context.Configuration)
                        .ReadFrom.Services(services)
                        .Enrich.FromLogContext());

                builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

                builder.Services.AddRazorComponents()
                    .AddInteractiveServerComponents(options =>
                    {
                        options.DetailedErrors = false;
                    });

                builder.Services.AddOptions<ClinicOptions>()
                    .Bind(builder.Configuration.GetSection(ClinicOptions.SectionName))
                    .Validate(
                        options => !string.IsNullOrWhiteSpace(options.Name),
                        "Clinic name must not be empty.")
                    .ValidateOnStart();

                builder.Services.AddApplicationService();

                builder.Services.AddInfrastructure(builder.Configuration);

                var app = builder.Build();

                await using (var scope = app.Services.CreateAsyncScope())
                {
                    var dbFactory = scope.ServiceProvider
                        .GetRequiredService<IDbContextFactory<ApplicationDbContext>>();

                    await using var dbContext = await dbFactory.CreateDbContextAsync();

                    app.Logger.LogInformation("Applying database migrations...");

                    await dbContext.Database.MigrateAsync();

                    app.Logger.LogInformation("Database migrations applied successfully.");

                    var roleManager = scope.ServiceProvider
                        .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

                    await IdentitySeeder.SeedRolesAsync(roleManager);
                }

                // Configure the HTTP request pipeline.
                app.UseExceptionHandler("/Error");

                app.UseSerilogRequestLogging();

                if (!app.Environment.IsDevelopment())
                {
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

                await app.RunAsync();
            }
            catch (Exception exception)
            {
                Log.Fatal(exception, "Application terminated unexpectedly");

                throw;
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }
    }
}
