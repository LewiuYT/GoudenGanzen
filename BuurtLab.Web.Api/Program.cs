using BuurtLab.Web.Business.Services;
using BuurtLab.Web.Data;
using BuurtLab.Web.Data.Repositories;
using BuurtLab.Web.Data.Seeders;
using Microsoft.EntityFrameworkCore;
public class Program {
    public static void Main(string[] args) {

        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<BuurtLabDbContext>(options =>
        options.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=BuurtLab;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30"));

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