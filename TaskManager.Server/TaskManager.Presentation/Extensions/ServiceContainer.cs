using Microsoft.Extensions.Options;

namespace TaskManager.Presentation.Extensions
{
    public static class ServiceContainer
    {
        public static void ConfigureCORS(this IServiceCollection services)
        {
            services.AddCors(Options =>
            {
                Options.AddPolicy("AllowAll",
                    builder =>
                    {
                        builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                    });
            });
        }
    }
}
