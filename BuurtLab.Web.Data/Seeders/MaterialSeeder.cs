using BuurtLab.Web.Data.Entities;
namespace BuurtLab.Web.Data.Seeders;

public class MaterialSeeder {
    static void Main(string[] args) {

        using (var ctx = new BuurtLabContext()) {
            var Material1 = new MaterialEntity() { Id = 3, Name = "AllTheModium", Description = "A material for all your needs" };
            var Material2 = new MaterialEntity() { Id = 4, Name = "Vibranium", Description = "A rare and valuable material" };
            var Material3 = new MaterialEntity() { Id = 5, Name = "Adamantium", Description = "A virtually indestructible material" };
            var Material4 = new MaterialEntity() { Id = 6, Name = "Unobtainium", Description = "A fictional material that is extremely rare and valuable" };

            ctx.Material.Add(Material1);
            ctx.Material.Add(Material2);
            ctx.Material.Add(Material3);
            ctx.Material.Add(Material4);
            ctx.SaveChanges();
        }
    }
}
