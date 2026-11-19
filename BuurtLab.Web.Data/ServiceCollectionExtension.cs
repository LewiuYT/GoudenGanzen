using BuurtLab.Web.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;
using AutoMapper

namespace BuurtLab.Web.Data;

public static class ServiceCollectionExtensions {

    public static IServiceCollection AddBusinessServices(this IServiceCollection services) {
        services.AddScoped<BuurtLabContext>();
        services.AddScoped<IMaterialRepository, MaterialRepository>();
        services.AddScoped<IBorrowerRepository, BorrowerRepository>();
        services.AddScoped<IBorrowingRepository, BorrowingRepository>();

        services.AddAutoMapper(cfg => { }, typeof(MaterialMapperProfile));

        return services;
    }
}
