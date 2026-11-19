using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Business.Mappers;
using BuurtLab.Web.Business.Services;
using BuurtLab.Web.Business.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace BuurtLab.Web.Business;

public static class ServiceCollectionExtensions {

    public static IServiceCollection AddBusinessServices(this IServiceCollection services) {
        
        services.AddScoped<IMaterialService, MaterialService>();
        
        services.AddValidatorsFromAssemblyContaining<BorrowingValidator>();
        services.AddAutoMapper(cfg => { }, typeof(MaterialMapperProfile));

        return services;
    }
}
