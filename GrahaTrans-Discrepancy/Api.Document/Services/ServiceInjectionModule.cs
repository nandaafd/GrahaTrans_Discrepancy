
namespace App.Api.Services
{
    public static class ServiceInjectionModule
    {
        public static IServiceCollection InjectServices(this IServiceCollection services)
        {
            services.AddTransient<Masters.ImsProductCategoryService, Masters.msProductCategoryService>();
            services.AddTransient<Masters.ImsUnitTypeService, Masters.msUnitTypeService>();
            return services;
        }
    }
}
