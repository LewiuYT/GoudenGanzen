namespace BuurtLab.WEB.API.Models;

public class BorrowingModel : BorrowingCreateModel {
    public int Id { get; set; }
    public DateTime DueDate { get; set; }
}