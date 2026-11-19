namespace BuurtLab.Web.Data.Entities;

public class BorrowerEntity {
    public int Id { get; set; }
    public string LastName { get; set; }
    public string FirstName { get; set; }
    public string PhoneNumber { get; set; }
    public string Email { get; set; }

    public string Street { get; set; }
    public string City { get; set; }
    public string PostalCode { get; set; }

    public ICollection<BorrowingEntity> Borrowings { get; set; }
}
