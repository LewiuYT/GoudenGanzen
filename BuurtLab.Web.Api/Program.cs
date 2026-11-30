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
        builder.Services.AddValidatorsFromAssemblyContaining<BorrowingValidator>();

        // Initialize and seed database
        var serviceProvider = builder.Services.BuildServiceProvider();
        var context = serviceProvider.GetRequiredService<BuurtLabContext>();

        try {
            // First, ensure the database exists
            context.Database.EnsureCreated();

            // Try to apply pending migrations
            var pendingMigrations = context.Database.GetPendingMigrations().ToList();
            if (pendingMigrations.Any()) {
                try {
                    context.Database.Migrate();
                }
                catch (Exception migrationEx) {
                    Console.WriteLine($"Migration failed, using EnsureCreated: {migrationEx.Message}");
                }
            }

            // Verify tables exist by querying the Materials table
            try {
                context.Database.ExecuteSqlRaw("SELECT 1 FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N''Materials''");
            }
            catch {
                // If the table doesn''t exist even after EnsureCreated, force a full recreation
                Console.WriteLine("Materials table not found, recreating database...");
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
            }
        }
        catch (Exception ex) {
            Console.WriteLine($"Database initialization error: {ex.Message}");
            throw;
        }

        // Seed initial data
        var materialSeeder = new MaterialSeeder(context);
        materialSeeder.Seed();

        var borrowerSeeder = new BorrowerSeeder();
        borrowerSeeder.Seed();

        var borrowingSeeder = new BorrowingSeeder();
        borrowingSeeder.Seed();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();


        app.UseHttpsRedirection();
        app.MapControllers();

        app.Run();


    }
}
