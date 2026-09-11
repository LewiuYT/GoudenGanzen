using BuurtLab.WEB.API.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace BuurtLab.WEB.API.Controllers;

[ApiController]
[Route("API/V1/[controller]")]
public class BorrowingController : ControllerBase
{
    private static List<BorrowingModel> _borrowings = new List<BorrowingModel>();
    [HttpGet]
    public ActionResult<IEnumerable<BorrowingModel>> GetAll()
    {
        return Ok(_borrowings);
    }

    [HttpGet("{id}")]
    public ActionResult<BorrowingModel> GetById(int id)
    {
        var borrowing = _borrowings.FirstOrDefault(b => b.Id == id);
        if (borrowing == null)
        {
            return NotFound();
        }
        return Ok(borrowing);
    }

    [HttpPost(Name = "CreateBorrowing")]
    public IActionResult CreateBorrowing([FromBody] BorrowingCreateModel borrowing)
    {      
        var borrowingModel = new BorrowingModel
        {
            Id = _borrowings.Count > 0 ? _borrowings.Max(m => m.Id) + 1 : 1,
            BorrowerId = borrowing.BorrowerId,
            MaterialId = borrowing.MaterialId,
            BorrowedAt = borrowing.BorrowedAt,
            ReturnedAt = borrowing.ReturnedAt
        };
        if (borrowing.BorrowerId < 0)
        {
            return BadRequest("BorrowerId must be greater than 0.");
        }
        if (borrowing.MaterialId < 0)
        {
            return BadRequest("MaterialId must be greater than 0.");
        }
        if (borrowing.BorrowedAt > DateTime.Now)
        {
            return BadRequest("BorrowedAt cannot be in the future.");
        }
        if (borrowing.ReturnedAt.HasValue && borrowing.ReturnedAt.Value < borrowing.BorrowedAt)
        {
            return BadRequest("ReturnedAt cannot be earlier than BorrowedAt.");
        }
        if (string.IsNullOrWhiteSpace(borrowing.BorrowerId?.ToString())) {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrowing.MaterialId?.ToString())) {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrowing.BorrowedAt.ToString())) {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrowing.ReturnedAt?.ToString())) {
            return BadRequest();
        }
        _borrowings.Add(borrowingModel);
        return Created($"/api/v1/materials/{borrowingModel.Id}", borrowingModel);
    }

    [HttpPut()]
    public IActionResult UpdateBorrowing([FromBody] BorrowingModel borrowing)
    {   
        var existingBorrowing = _borrowings.FirstOrDefault(b => b.Id == borrowing.Id);
        if (existingBorrowing == null)
        {
            return NotFound();
        }
        existingBorrowing.BorrowerId = borrowing.BorrowerId;
        existingBorrowing.MaterialId = borrowing.MaterialId;
        existingBorrowing.BorrowedAt = borrowing.BorrowedAt;
        existingBorrowing.ReturnedAt = borrowing.ReturnedAt;
        if (borrowing.BorrowerId < 0)
        {
            return BadRequest("BorrowerId must be greater than 0.");
        }
        if (borrowing.MaterialId < 0)
        {
            return BadRequest("MaterialId must be greater than 0.");
        }
        if (borrowing.BorrowedAt > DateTime.Now)
        {
            return BadRequest("BorrowedAt cannot be in the future.");
        }
        if (borrowing.ReturnedAt.HasValue && borrowing.ReturnedAt.Value < borrowing.BorrowedAt)
        {
            return BadRequest("ReturnedAt cannot be earlier than BorrowedAt.");
        }
        if (string.IsNullOrWhiteSpace(borrowing.BorrowerId?.ToString())) {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrowing.MaterialId?.ToString())) {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrowing.BorrowedAt.ToString())) {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrowing.ReturnedAt?.ToString())) {
            return BadRequest();
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var borrowing = _borrowings.FirstOrDefault(b => b.Id == id);
        if (borrowing == null)
        {
            return NotFound();
        }

        _borrowings.Remove(borrowing);
        return NoContent();
    }

}