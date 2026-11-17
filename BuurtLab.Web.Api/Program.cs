using BuurtLab.Web.Business.Services;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Data.Seeders;
using BuurtLab.Web.Data.Validators;
using FluentValidation;
public class Program {
    public static void Main(string[] args) {



        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen();
        builder.Services.AddScoped<IBorrowingService, BorrowingService>();
        builder.Services.AddScoped<IBorrowingRepository, BorrowingRepository>();
        builder.Services.AddValidatorsFromAssemblyContaining<BorrowingValidator>();

        var seeder = new MaterialSeeder();
        seeder.Seed();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();

        
    }
}