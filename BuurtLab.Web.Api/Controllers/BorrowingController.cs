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
        _borrowings.Add(borrowingModel);
        return Created($"/api/v1/materials/{borrowingModel.Id}", borrowingModel);
    }
}