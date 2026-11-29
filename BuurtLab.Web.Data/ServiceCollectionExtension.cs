using BuurtLab.Web.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;
using BuurtLab.Web.Data.Interfaces;

namespace BuurtLab.Web.Data;

public static class ServiceCollectionExtensions {

    public static IServiceCollection AddDataServices(this IServiceCollection services) {
        services.AddScoped<BuurtLabContext>();
        services.AddScoped<IMaterialRepository, MaterialRepository>();
        services.AddScoped<IBorrowerRepository, BorrowerRepository>();
        services.AddScoped<IBorrowingRepository, BorrowingRepository>();

        return services;
    }
}
