using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Models.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BuurtLab.Web.Api.Controllers;

[ApiController]
[Route("API/V1/[controller]")]
public class BorrowerController : ControllerBase {
    private readonly IBorrowerService _service;
    private readonly IValidator<BorrowerCreateModel> _validator;

    public BorrowerController(IBorrowerService service, IValidator<BorrowerCreateModel> validator) {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    [HttpGet(Name = "GetAllBorrowers")]
    public IActionResult GetAll() {
        return Ok(_service.GetAll());
    }

    [HttpGet("SelectList", Name = "BorrowerSelectList")]
    public IActionResult GetBorrowerSelectList() {
        var result = _service.GetAll().Select(x => new SelectListItem {
            Id = x.Id,
            DisplayText = $"{x.FirstName} {x.LastName} {x.Street} {x.PostalCode} {x.City}"
        });
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetBorrowerById")]
    public IActionResult GetById(int id) {
        var responseModel = _service.GetById(id);
        if (responseModel == null) {
            return NotFound();
        }
        return Ok(responseModel);
    }

    [HttpPost(Name = "CreateBorrower")]
    public IActionResult CreateBorrower([FromBody] BorrowerCreateModel borrower) {
        var validation = _validator.Validate(borrower);
        if (!validation.IsValid) {
            return BadRequest(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var created = _service.Add(new BorrowerModel {
            FirstName = borrower.FirstName,
            LastName = borrower.LastName,
            PhoneNumber = borrower.PhoneNumber,
            Email = borrower.Email,
            Street = borrower.Street,
            PostalCode = borrower.PostalCode,
            City = borrower.City
        });

        return CreatedAtRoute("GetBorrowerById", new { id = created.Id }, created);
    }

    [HttpPut("{id}", Name = "UpdateBorrower")]
    public IActionResult UpdateBorrower(int id, [FromBody] BorrowerModel borrower) {
        var existing = _service.GetById(id);
        if (existing == null) {
            return NotFound();
        }

        var validation = _validator.Validate(borrower);
        if (!validation.IsValid) {
            return BadRequest(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        existing.FirstName = borrower.FirstName;
        existing.LastName = borrower.LastName;
        existing.Email = borrower.Email;
        existing.PhoneNumber = borrower.PhoneNumber;
        _service.Update(existing);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) {
        return Ok(_service.Delete(id));
    }
}