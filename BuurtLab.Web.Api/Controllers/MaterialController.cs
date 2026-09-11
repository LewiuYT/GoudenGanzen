using BuurtLab.Web.Api.Models;
using BuurtLab.WEB.API.Models;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace BuurtLab.WEB.API.Controllers;

[ApiController]
[Route("API/V1/[controller]")]
public class MaterialController : ControllerBase {
    private bool _isInitialized = false;
    private static List<MaterialModel> _materialsList { get; set; } = [];

    public MaterialController() {
        if (_isInitialized) {
            return;
        }
        _materialsList.Add(new MaterialModel {
            Id = 1,
            Name = "Plastic",
            Description = "Plastic is plastikich"
        });

        _materialsList.Add(new MaterialModel {
            Id = 2,
            Name = "Wood",
            Description = "Wood is wooden"
        });
        _isInitialized = true;
    }

    [HttpGet(Name = "GetAllMaterials")]
    public IActionResult GetAll() {
        return Ok(_materialsList);
    }
    [HttpGet("SelectList" , Name ="MaterialSelectList")]
    public IActionResult GetMaterialSelectList()
    {
        var result = _materialsList.Select(x => new SelectListItem { Id = x.Id , Name = x.Name });
        return Ok(result);
    }


    [HttpGet("{id}", Name = "GetMaterialById")]
    public IActionResult GetById(int id) {
        var responseModel = _materialsList.FirstOrDefault(m => m.Id == id);
        if (responseModel == null) {
            return NotFound();
        }
        return Ok(responseModel);
    }
    [HttpPost(Name = "CreateMaterial")]
    public IActionResult CreateMaterial([FromBody] MaterialCreateModel material) {
        var materialModel = new MaterialModel {
            Id = _materialsList.Count > 0 ? _materialsList.Max(m => m.Id) + 1 : 1,
            Name = material.Name,
            Description = material.Description
        };
        _materialsList.Add(materialModel);
        return Created($"/api/v1/materials/{materialModel.Id}", materialModel);
    }

    [HttpPut()]
    public IActionResult UpdateMaterial([FromBody] MaterialModel material) {
        var existingMaterial = _materialsList.FirstOrDefault(m => m.Id == material.Id);
        if (existingMaterial == null) {
            return NotFound();
        }
        existingMaterial.Name = material.Name;
        existingMaterial.Description = material.Description;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) {
        MaterialModel? material = _materialsList.FirstOrDefault(m => m.Id == id);
        if (material is null) {
            return NotFound();
        }
        _materialsList.Remove(material);
        return NoContent();
    }
}