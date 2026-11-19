using BuurtLab.Web.Models.Models;
using Microsoft.AspNetCore.Mvc;
using BuurtLab.Web.Business.Interfaces;

namespace BuurtLab.Web.Api.Controllers;

[ApiController]
[Route("API/V1/[controller]")]
public class MaterialController : ControllerBase {
    private readonly IMaterialService _service;

    public MaterialController(IMaterialService service) {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet(Name = "GetAllMaterials")]
    public IActionResult GetAll() {
        return Ok(_service.GetAll());
    }

    [HttpGet("SelectList" , Name ="MaterialSelectList")]
    public IActionResult GetMaterialSelectList()
    {
        var result = _service.GetMaterialSelectList().Select(x => new SelectListItem { Id = x.Id , DisplayText = x.Name });
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetMaterialById")]
    public IActionResult GetById(int id) {
        var responseModel = _service.GetById(id);
        if (responseModel == null) {
            return NotFound();
        }
        return Ok(responseModel);
    }

    [HttpPost(Name = "CreateMaterial")]
    public IActionResult CreateMaterial([FromBody] MaterialCreateModel material) {
        var materialModel = new MaterialModel {
            Id = _service.GetAll().Count > 0 ? _service.GetAll().Max(m => m.Id) + 1 : 1,
            Name = material.Name,
            Description = material.Description
        };
        _service.Add(materialModel);
        return Created($"/api/v1/materials/{materialModel.Id}", materialModel);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateMaterial(int id, [FromBody] MaterialModel material) {
        var existingMaterial = _service.GetById(id);
        if (existingMaterial == null) {
            return NotFound();
        }

        existingMaterial.Name = material.Name;
        existingMaterial.Description = material.Description;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) {
        return Ok(_service.Delete(id));
    }
}