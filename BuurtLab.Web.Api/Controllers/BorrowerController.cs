using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuurtLab.Web.Api.Controllers;

[ApiController]
[Route("API/V1/[controller]")]
public class BorrowerController : ControllerBase
{
    private readonly IBorrowerService _service;

    public BorrowerController(IBorrowerService service) {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet(Name = "GetAllBorrowers")]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("SelectList", Name = "BorrowerSelectList")]
    public IActionResult GetBorrowerSelectList()
    {
        var result = _service.GetAll().Select(x => new SelectListItem { Id = x.Id, DisplayText = $"{x.FirstName} {x.LastName} { x.Street } { x.PostalCode } { x.City }", });
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetBorrowerById")]
    public IActionResult GetById(int id)
    {
        var responseModel = _service.GetById(id);
        if (responseModel == null)
        {
            return NotFound();
        }
        return Ok(responseModel);
    }

    [HttpPost(Name = "CreateBorrower")]
    public IActionResult CreateBorrower([FromBody] BorrowerCreateModel borrower)
    {
        var borrowerModel = new BorrowerModel
        {
            Id = _service.GetAll().Count > 0 ? _service.GetAll().Max(b => b.Id) + 1 : 1,
            FirstName = borrower.FirstName,
            LastName = borrower.LastName,
            PhoneNumber = borrower.PhoneNumber,
            Email = borrower.Email,
            Street = borrower.Street,
            PostalCode = borrower.PostalCode,
            City = borrower.City
        };
        _service.Add(borrowerModel);
        return Created($"/api/v1/borrowers/{borrowerModel.Id}", borrowerModel);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateBorrower(int id, [FromBody] BorrowerModel borrower)
    {
        var existingBorrower = _service.GetById(id);
        if (existingBorrower == null)
        {
            return NotFound();
        }

        existingBorrower.FirstName = borrower.FirstName;
        existingBorrower.LastName = borrower.LastName;
        existingBorrower.PhoneNumber = borrower.PhoneNumber;
        existingBorrower.Email = borrower.Email;
        existingBorrower.Street = borrower.Street;
        existingBorrower.PostalCode = borrower.PostalCode;
        existingBorrower.City = borrower.City;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        return Ok(_service.Delete(id));
    }
}