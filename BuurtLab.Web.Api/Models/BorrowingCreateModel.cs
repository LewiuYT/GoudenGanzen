namespace BuurtLab.WEB.API.Models;

public class BorrowingCreateModel {
    public int BorrowerId { get; set; }
    public int MaterialId { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }

    public DateTime? DueDate { get; set; }
}
