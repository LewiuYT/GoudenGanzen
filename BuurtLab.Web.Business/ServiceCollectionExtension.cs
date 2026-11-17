using BuurtLab.Web.Business.Mappers;
using BuurtLab.Web.Business.Services;
using BuurtLab.Web.Data;
using BuurtLab.Web.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BuurtLab.Web.Business;

public static class ServiceCollectionExtensions {

    public static IServiceCollection AddBusinessServices(this IServiceCollection services) {
        services.AddScoped<BuurtLabContext>();
        services.AddScoped<IMaterialService, MaterialService>();

        services.AddAutoMapper(Assembly.GetAssembly(typeof(MaterialMapperProfile)));

        return services;
    }
}
