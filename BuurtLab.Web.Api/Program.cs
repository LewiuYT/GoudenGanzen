using BuurtLab.Web.Business;
using BuurtLab.Web.Data;
using BuurtLab.Web.Data.Interfaces;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Data.Seeders;
using BuurtLab.Web.Data.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

public class Program {
    public static void Main(string[] args) {

        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen();
        builder.Services.AddBusinessServices();
        builder.Services.AddScoped<IMaterialRepository, MaterialRepository>();
        builder.Services.AddScoped<IBorrowerRepository, BorrowerRepository>();
        builder.Services.AddScoped<IBorrowingRepository, BorrowingRepository>();

        builder.Services.AddDbContext<BuurtLabDBContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("BuurtLab")));

        builder.Services.AddValidatorsFromAssemblyContaining<BorrowerValidator>();

        var app = builder.Build();
        using (var scope = app.Services.CreateScope()) {
            var context = scope.ServiceProvider.GetRequiredService<BuurtLabDBContext>();

            context.Database.Migrate();

            new MaterialSeeder(context).Seed();
            new BorrowerSeeder(context).Seed();
            new BorrowingSeeder(context).Seed();
        }
        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();
    }


}