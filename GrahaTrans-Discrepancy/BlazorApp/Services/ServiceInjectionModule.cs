namespace BlazorApp.Services
{
    public static class ServiceInjectionModule
    {
        public static IServiceCollection InjectService(this IServiceCollection services)
        {
            services.AddScoped<ProductCategoryService, ProductCategoryService>();
            services.AddScoped<ProductUnitService, ProductUnitService>();
            return services;
        }
    }
}
