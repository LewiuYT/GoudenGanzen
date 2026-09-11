namespace BuurtLab.Web.Api.Models;

public class BorrowingCreateModel {
    public int BorrowerId { get; set; }
    public int MaterialId { get; set; }
    public int LoanDurationDays { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }

}
