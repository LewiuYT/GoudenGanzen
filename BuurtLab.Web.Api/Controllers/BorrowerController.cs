using BuurtLab.Web.Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuurtLab.Web.Api.Controllers;

[ApiController]
[Route("API/V1/[controller]")]

public class BorrowerController : Controller
{
    private static List<BorrowerModel> borrowerList { get; set; } = [];

    public BorrowerController()
    {
        if (borrowerList.Count > 0) 
            return;

        borrowerList.Add(new BorrowerModel
        {
            Id = 1,
            LastName = "Piraat",
            FirstName = "Piet",
            Email = "piet.piraat@gmail.com",
            PhoneNumber = "O422 11 33 44"
        });

        borrowerList.Add(new BorrowerModel
        {
            Id = 2,
            LastName = "Ben",
            FirstName = "Ik",
            Email = "ik.ben@gmail.com",
            PhoneNumber = "0488 67 89 00"
        });
    }

    [HttpGet(Name = "GetAllBorrows")]
    public IActionResult GetAll()
    {
        return Ok(borrowerList);
    }
    
    [HttpGet("SelectList",Name = "GetBorrowerSelectList")]
    public IActionResult GetBorrowerSelectList()
    {
        
        var result = borrowerList.Select(x => new SelectListItem { Id = x.Id, Name = x.FirstName + " " + x.LastName });
        return Ok(result);
    } 


    [HttpGet("{id}", Name = "GetBorrowerById")]
    public IActionResult GetById(int id)
    {
        var responseModel = borrowerList.FirstOrDefault(m => m.Id == id);
        if (responseModel == null)
        {
            return NotFound();
        }
        return Ok(responseModel);
    }

    [HttpPost(Name = "CreateBorrower")]
    
    public IActionResult CreateBorrower([FromBody] BorrowerCreateModel borrower)
    {
        if (string.IsNullOrWhiteSpace(borrower.FirstName) || string.IsNullOrWhiteSpace(borrower.LastName) || string.IsNullOrWhiteSpace(borrower.PhoneNumber) || (string.IsNullOrWhiteSpace(borrower.Email)))
        {
            return BadRequest();
        }
        var borrowModel = new BorrowerModel
        {
            Id = borrowerList.Count > 0 ? borrowerList.Max(m => m.Id) + 1 : 1,
            LastName = borrower.LastName,
            FirstName = borrower.FirstName,
            Email = borrower.Email,
            PhoneNumber = borrower.PhoneNumber
        };
        borrowerList.Add(borrowModel);
        return Created($"/api/v1/borrower/{borrowModel.Id}", borrowModel);
    }

    [HttpPut()]
    public IActionResult UpdateBorrower([FromBody] BorrowerModel borrower)
    {
        if (string.IsNullOrWhiteSpace(borrower.FirstName) || string.IsNullOrWhiteSpace(borrower.LastName) || string.IsNullOrWhiteSpace(borrower.PhoneNumber) || (string.IsNullOrWhiteSpace(borrower.Email)))
        {
            return BadRequest();
        }
        var existingBorrower = borrowerList.FirstOrDefault(m => m.Id == borrower.Id);
        if (existingBorrower == null)
        {
            return NotFound();
        }
        existingBorrower.LastName = borrower.LastName;
        existingBorrower.FirstName = borrower.FirstName;
        existingBorrower.Email = borrower.Email;
        existingBorrower.PhoneNumber = borrower.PhoneNumber;

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        BorrowerModel? borrower = borrowerList.FirstOrDefault(m => m.Id == id);
        if (borrower is null)
        {
            return NotFound();
        }
        borrowerList.Remove(borrower);
        return NoContent();
    }


}
