using Ecom.Core;
using Ecom.Infrastructure;
using Ecom.Infrastructure.Data.Seed;
using Ecom.Service;
using Microsoft.Extensions.FileProviders;

namespace Ecom.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddAPIDependencyInjection(builder.Configuration, builder.Environment);
            builder.Services.AddCoreDependencyInjection(builder.Configuration);
            builder.Services.AddRepositoryDependencyInjection(builder.Configuration);
            builder.Services.AddServicesDependencyInjection(builder.Configuration);

            var app = builder.Build();

            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles(new StaticFileOptions { FileProvider = app.Services.GetRequiredService<IFileProvider>() });
            app.UseCors(DependencyInjection.CorsPolicy);
            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            app.MapHealthChecks("/health");

            await DbInitializer.InitializeAsync(app.Services);

            await app.RunAsync();
        }
    }
}
