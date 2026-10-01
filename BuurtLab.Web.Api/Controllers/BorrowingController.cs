using BuurtLab.Web.Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuurtLab.Web.Api.Controllers;

[ApiController]
[Route("API/V1/[controller]")]
public class BorrowingController : ControllerBase {
    private static List<BorrowingModel> _borrowings = new List<BorrowingModel>();

    public BorrowingController()
    {
        if (_borrowings.Count > 0)
            return;

        _borrowings.Add(new BorrowingModel  
        {
            Id = 1,
            BorrowerId = 1,
            MaterialId = 1,
            LoanDurationDays = 7,
            BorrowedAt = DateTime.Now,
            ReturnedAt = null
        });

        _borrowings.Add(new BorrowingModel
        {
            Id = 2,
            BorrowerId = 2,
            MaterialId = 2,
            LoanDurationDays = 7,
            BorrowedAt = DateTime.Now,
            ReturnedAt = null
        });
    }
  

    [HttpGet]
    public ActionResult<IEnumerable<BorrowingModel>> GetAll() {
        return Ok(_borrowings);
    }

    [HttpGet("{id}")]
    public ActionResult<BorrowingModel> GetById(int id) {
        var borrowing = _borrowings.FirstOrDefault(b => b.Id == id);
        if (borrowing == null) {
            return NotFound();
        }
        return Ok(borrowing);
    }

    [HttpPost(Name = "CreateBorrowing")]
    public IActionResult CreateBorrowing([FromBody] BorrowingCreateModel borrowing) {

        var borrowingModel = new BorrowingModel {
            Id = _borrowings.Count > 0 ? _borrowings.Max(m => m.Id) + 1 : 1,
            BorrowerId = borrowing.BorrowerId,
            MaterialId = borrowing.MaterialId,
            BorrowedAt = borrowing.BorrowedAt,
            LoanDurationDays = borrowing.LoanDurationDays,
            ReturnedAt = borrowing.ReturnedAt,
            DueDate = borrowing.BorrowedAt.AddDays(borrowing.LoanDurationDays),
        };
        if (borrowing.BorrowerId < 0 || borrowing.MaterialId < 0) {
            return BadRequest("Your Id must be greater than 0.");
        }
        if (borrowing.BorrowedAt > DateTime.Now) {
            return BadRequest("BorrowedAt cannot be in the future.");
        }
        if (borrowing.ReturnedAt.HasValue && borrowing.ReturnedAt.Value > DateTime.Now) {
            return BadRequest("ReturnedAt cannot be in the future.");
        }
        if (borrowing.ReturnedAt.HasValue && borrowing.ReturnedAt.Value < borrowing.BorrowedAt) {
            return BadRequest("ReturnedAt cannot be earlier than BorrowedAt.");
        }
        _borrowings.Add(borrowingModel);
        return Created($"/api/v1/borrowings/{borrowingModel.Id}", borrowingModel);
    }

    [HttpPut()]
    public IActionResult UpdateBorrowing([FromBody] BorrowingModel borrowing) {
        var existingBorrowing = _borrowings.FirstOrDefault(b => b.Id == borrowing.Id);
        if (existingBorrowing == null) {
            return NotFound();
        }
        existingBorrowing.BorrowerId = borrowing.BorrowerId;
        existingBorrowing.MaterialId = borrowing.MaterialId;
        existingBorrowing.BorrowedAt = borrowing.BorrowedAt;
        existingBorrowing.ReturnedAt = borrowing.ReturnedAt;

        if (borrowing.BorrowerId < 0 || borrowing.MaterialId < 0) {
            return BadRequest("Your Id must be greater than 0.");
        }
        if (borrowing.BorrowedAt > DateTime.Now) {
            return BadRequest("BorrowedAt cannot be in the future.");
        }
        if (borrowing.ReturnedAt.HasValue && borrowing.ReturnedAt.Value < borrowing.BorrowedAt) {
            return BadRequest("ReturnedAt cannot be earlier than BorrowedAt.");
        }
        if (string.IsNullOrWhiteSpace(borrowing.BorrowedAt.ToString()) || string.IsNullOrWhiteSpace(borrowing.ReturnedAt?.ToString())) {
            return BadRequest();
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) {
        var borrowing = _borrowings.FirstOrDefault(b => b.Id == id);
        if (borrowing == null) {
            return NotFound();
        }

        _borrowings.Remove(borrowing);
        return NoContent();
    }

}