namespace BuurtLab.Web.Data.Entities
{
    public class MaterialEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public virtual ICollection<BorrowingsEntity> Borrowings { get; set; }
    }
}
