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

        builder.Services.AddValidatorsFromAssemblyContaining<BorrowerValidator>();

        var app = builder.Build();

        // Create/update the database from the migrations, then seed it.
        // Runs after Build() so it uses the real DI container (and does not run
        // when the EF tools, e.g. Add-Migration, only build the host).
        using (var scope = app.Services.CreateScope()) {
            var context = scope.ServiceProvider.GetRequiredService<BuurtLabContext>();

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