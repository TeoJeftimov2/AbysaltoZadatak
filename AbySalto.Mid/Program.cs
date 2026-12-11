using AbySalto.Mid.Application;
using AbySalto.Mid.Infrastructure;
using AbySalto.Mid.Infrastructure.Persistence;

namespace AbySalto.Mid
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services
                .AddPresentation(builder.Configuration)
                .AddApplication()
                .AddInfrastructure(builder.Configuration);

            var app = builder.Build();

            if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
            {
                await app.Services.MigrateDatabaseAsync();
            }

            app.UseExceptionHandler();
            app.UseStatusCodePages();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "AbySalto Mid API v1");
                    // At /swagger, so the site root is free for the SPA proxy to send the browser to the client.
                    options.RoutePrefix = "swagger";
                });
            }

            // Not in Development: the Vite dev server proxies /api to the API over plain HTTP. A redirect to the
            // https port sends the browser to another origin, and browsers drop the Authorization header when
            // following such a redirect, so every authenticated request would arrive without its token.
            if (!app.Environment.IsDevelopment())
                app.UseHttpsRedirection();

            app.UseCors(DependencyInjection.FrontendCorsPolicy);

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}
