using CognyWorker.Repository.RM;
using CognyWorker.Services.Jobs;
using CognyWorker.Context;

namespace CognyWorker.Infrastructure
{
    public static class ServiceRegistration
    {
        public static void AddServices(this IServiceCollection services)
        {
            services.AddSingleton<CognyJob>();
            services.AddSingleton<SkoreJob>();
            services.AddSingleton<CultureJob>();
        }
    }
}
