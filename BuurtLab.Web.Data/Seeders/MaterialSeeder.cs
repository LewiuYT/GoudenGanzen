using BuurtLab.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;
namespace BuurtLab.Web.Data.Seeders;

public class MaterialSeeder {
    private readonly BuurtLabDbContext _ctx;

    public MaterialSeeder(DbContextOptions<BuurtLabDbContext> options) {
        _ctx = new BuurtLabDbContext(options);
    }
    public void Seed() {

        if (_ctx.MaterialEntities.Any()) {
            return;
        }

        var Material1 = new MaterialEntity() {
            Name = "AllTheModium",
            Description = "A material for all your needs"
        };
        var Material2 = new MaterialEntity() {
            Name = "Vibranium",
            Description = "A rare and valuable material"
        };
        var Material3 = new MaterialEntity() {
            Name = "Adamantium",
            Description = "A virtually indestructible material"
        };
        var Material4 = new MaterialEntity() {
            Name = "Unobtainium",
            Description = "A fictional material that is extremely rare and valuable"
        };

        _ctx.MaterialEntities.Add(Material1);
        _ctx.MaterialEntities.Add(Material2);
        _ctx.MaterialEntities.Add(Material3);
        _ctx.MaterialEntities.Add(Material4);
        _ctx.SaveChanges();
    }
}
