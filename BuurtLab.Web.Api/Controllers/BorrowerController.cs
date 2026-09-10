using BuurtLab.WEB.API.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuurtLab.WEB.API.Controllers;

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
            LastName = "piet",
            FirstName = "Piraat",
            Email = "piet.piraat@gmail.com"
        });

        borrowerList.Add(new BorrowerModel
        {
            Id = 2,
            LastName = "ik",
            FirstName = "ben",
            Email = "ik.ben@gmail.com"
        });
    }

    [HttpGet(Name = "GetAllBorrows")]
    public IActionResult GetAll()
    {
        return Ok(borrowerList);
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
    
    public IActionResult CreateMaterial([FromBody] BorrowerCreateModel borrower)
    {
        if (string.IsNullOrWhiteSpace(borrower.FirstName))
        {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrower.LastName))
        {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrower.PhoneNumber))
        {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrower.Email))
        {
            return BadRequest();
        }
        var borrowModel = new BorrowerModel
        {
            Id = borrowerList.Count > 0 ? borrowerList.Max(m => m.Id) + 1 : 1,
            LastName = borrower.LastName,
            FirstName = borrower.FirstName,
            Email = borrower.Email
        };
        borrowerList.Add(borrowModel);
        return Created($"/api/v1/borrower/{borrowModel.Id}", borrowModel);
    }

    [HttpPut()]
    public IActionResult UpdateMaterial([FromBody] BorrowerModel borrower)
    {
        var existingMaterial = borrowerList.FirstOrDefault(m => m.Id == borrower.Id);
        if (existingMaterial == null)
        {
            return NotFound();
        }
        if (string.IsNullOrWhiteSpace(borrower.FirstName))
        {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrower.LastName))
        {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrower.PhoneNumber))
        {
            return BadRequest();
        }
        if (string.IsNullOrWhiteSpace(borrower.Email))
        {
            return BadRequest();
        }
        existingMaterial.LastName = borrower.LastName;
        existingMaterial.FirstName = borrower.FirstName;
        existingMaterial.Email = borrower.Email;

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
