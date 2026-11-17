using BuurtLab.Web.Business;
using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Business.Services;
using BuurtLab.Web.Data;
using BuurtLab.Web.Data.Interfaces;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Data.Seeders;
using BuurtLab.Web.Data.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<BuurtLabDbContext>(options =>
        {
            options.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BuurtLab;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        });

        builder.Services.AddScoped<IBorrowingService, BorrowingService>();
        builder.Services.AddScoped<IBorrowingRepository, BorrowingRepository>();
        builder.Services.AddValidatorsFromAssemblyContaining<BorrowingValidator>();
        builder.Services.AddBusinessServices();
        builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();

        // var seeder = new MaterialSeeder(options);
        // seeder.Seed();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();
    }
}