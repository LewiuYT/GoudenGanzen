using BuurtLab.Web.Data.Interfaces;
using BuurtLab.Web.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace BuurtLab.Web.Data;

public static class ServiceCollectionExtensions {

    public static IServiceCollection AddDataServices(this IServiceCollection services) {
        services.AddScoped<BuurtLabDBContext>();
        services.AddScoped<IMaterialRepository, MaterialRepository>();
        services.AddScoped<IBorrowerRepository, BorrowerRepository>();
        services.AddScoped<IBorrowingRepository, BorrowingRepository>();

        return services;
    }
}
