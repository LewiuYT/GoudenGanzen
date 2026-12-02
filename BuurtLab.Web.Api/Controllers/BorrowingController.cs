using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Models.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BuurtLab.Web.Api.Controllers;

[ApiController]
[Route("API/V1/[controller]")]
public class BorrowingController : ControllerBase {
    private readonly IBorrowingService _service;
    private readonly IValidator<BorrowingCreateModel> _validator;

    public BorrowingController(IBorrowingService service, IValidator<BorrowingCreateModel> validator) {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    [HttpGet]
    public ActionResult<IEnumerable<BorrowingModel>> GetAll() {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id}", Name = "GetBorrowingById")]
    public ActionResult<BorrowingModel> GetById(int id) {
        var borrowing = _service.GetById(id);
        if (borrowing == null) {
            return NotFound();
        }
        return Ok(borrowing);
    }

    [HttpPost(Name = "CreateBorrowing")]
    public IActionResult CreateBorrowing([FromBody] BorrowingCreateModel borrowing) {
        var validation = _validator.Validate(borrowing);
        if (!validation.IsValid) {
            return BadRequest(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var created = _service.Add(new BorrowingModel {
            BorrowerId = borrowing.BorrowerId,
            MaterialId = borrowing.MaterialId,
            BorrowedAt = borrowing.BorrowedAt,
            LoanDurationDays = borrowing.LoanDurationDays,
            ReturnedAt = borrowing.ReturnedAt,
            DueDate = borrowing.BorrowedAt.AddDays(borrowing.LoanDurationDays)
        });

        return CreatedAtRoute("GetBorrowingById", new { id = created.Id }, created);
    }

    [HttpPut("{id}", Name = "UpdateBorrowing")]
    public IActionResult UpdateBorrowing(int id, [FromBody] BorrowingModel borrowing) {
        var existing = _service.GetById(id);
        if (existing == null) {
            return NotFound();
        }

        var validation = _validator.Validate(borrowing);
        if (!validation.IsValid) {
            return BadRequest(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        existing.BorrowerId = borrowing.BorrowerId;
        existing.MaterialId = borrowing.MaterialId;
        existing.BorrowedAt = borrowing.BorrowedAt;
        existing.ReturnedAt = borrowing.ReturnedAt;
        existing.LoanDurationDays = borrowing.LoanDurationDays;
        existing.DueDate = existing.BorrowedAt.AddDays(existing.LoanDurationDays);
        _service.Update(existing);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) {
        var borrowing = _service.GetById(id);
        if (borrowing == null) {
            return NotFound();
        }

        _service.Delete(id);
        return NoContent();
    }
}