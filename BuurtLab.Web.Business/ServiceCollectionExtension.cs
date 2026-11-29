using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Business.Mappers;
using BuurtLab.Web.Business.Services;
using BuurtLab.Web.Data;
using Microsoft.Extensions.DependencyInjection;

namespace BuurtLab.Web.Business;

public static class ServiceCollectionExtensions {

    public static IServiceCollection AddBusinessServices(this IServiceCollection services) {
        services.AddScoped<BuurtLabContext>();
        services.AddScoped<MaterialMapperProfile>();
        services.AddScoped<BorrowerMapperProfile>();
        services.AddScoped<BorrowingMapperProfile>();
        services.AddScoped<IMaterialService, MaterialService>();
        services.AddScoped<IBorrowerService, BorrowerService>();
        services.AddScoped<IBorrowingService, BorrowingService>();

        services.AddAutoMapper(cfg => { }, typeof(MaterialMapperProfile));

        return services;
    }
}
