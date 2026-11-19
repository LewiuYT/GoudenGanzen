using BuurtLab.Web.Business;
using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Business.Services;
using BuurtLab.Web.Data;
using BuurtLab.Web.Data.Interfaces;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Data.Seeders;
using BuurtLab.Web.Data.Validators;
using FluentValidation;
public class Program {
    public static void Main(string[] args) {

        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen();
        builder.Services.AddBusinessServices();
        builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();
        builder.Services.AddScoped<IBorrowerRepository, BorrowerRepository>();
        builder.Services.AddScoped<IBorrowingRepository, BorrowingRepository>();

        builder.Services.AddValidatorsFromAssemblyContaining<BorrowerValidator>();
        builder.Services.AddValidatorsFromAssemblyContaining<BorrowingValidator>();

        // var seeder = new MaterialSeeder();



        var seeder = new MaterialSeeder(builder.Services.BuildServiceProvider().GetRequiredService<BuurtLabContext>());
        seeder.Seed();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();


        app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();

        
    }
}