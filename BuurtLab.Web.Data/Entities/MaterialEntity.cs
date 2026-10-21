using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuurtLab.Web.Data.Entities
{
    [Table("Materials")]
    public class MaterialEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        [StringLength(250)]
        public string Description { get; set; }

        public ICollection<BorrowingsEntity> Borrowings { get; set; }
    }
}
