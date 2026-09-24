namespace BuurtLab.Web.Models.Models;

public class BorrowingCreateModel {
    public int BorrowerId { get; set; }
    public int MaterialId { get; set; }
    public int LoanDurationDays { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }

}
