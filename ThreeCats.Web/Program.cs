using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
            var builder = WebApplication.CreateBuilder(args);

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

                await dbContext.Database.MigrateAsync();

                var roleManager = scope.ServiceProvider
                    .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

                await IdentitySeeder.SeedRolesAsync(roleManager);
            }

            // Configure the HTTP request pipeline.
            app.UseExceptionHandler("/Error");

            if (!app.Environment.IsDevelopment())
            {                
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
