using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Modeline.Business.Services;

namespace Modeline.Business;

public static class BusinessRegistrar
{
    public static void AddBusiness(this IServiceCollection services)
    {
        services.AddTransient<ProductService>();
        services.AddTransient<FixedCostService>();
        services.AddTransient<DifficultyCoefficientService>();
        services.AddTransient<MaterialCoefficientService>();
        services.AddTransient<CalculateCostService>();
        services.AddValidatorsFromAssembly(typeof(BusinessRegistrar).Assembly);
        services.AddMemoryCache();
    }
}
