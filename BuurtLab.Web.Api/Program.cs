using BuurtLab.Web.Business.Services;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Data.Seeders;
public class Program {
    public static void Main(string[] args) {

        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen();
        
        var seeder = new MaterialSeeder();
        seeder.Seed();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();

        builder.Services.AddScoped<IBorrowingService, BorrowingService>();
        builder.Services.AddScoped<IBorrowingRepository, BorrowingRepository>();
    }
}