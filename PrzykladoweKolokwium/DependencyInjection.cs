using System.Reflection;
namespace PrzykladoweKolokwium
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
           services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            services.AddDbContext<PlatformDbContext>();
            return services;
        }
    }
}
