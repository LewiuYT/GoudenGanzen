using BuurtLab.Web.Business.Interfaces;
using BuurtLab.Web.Models.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace BuurtLab.Web.Api.Controllers;

[ApiController]
[Route("API/V1/[controller]")]
public class MaterialController : ControllerBase {
    private readonly IMaterialService _service;
    private readonly IValidator<MaterialCreateModel> _validator;

    public MaterialController(IMaterialService service, IValidator<MaterialCreateModel> validator) {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    [HttpGet(Name = "GetAllMaterials")]
    public IActionResult GetAll() {
        return Ok(_service.GetAll());
    }

    [HttpGet("SelectList", Name = "MaterialSelectList")]
    public IActionResult GetMaterialSelectList() {
        var result = _service.GetAll()
            .Select(x => new SelectListItem { Id = x.Id, DisplayText = x.Name });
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
        var validation = _validator.Validate(material);
        if (!validation.IsValid) {
            return BadRequest(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        var created = _service.Add(new MaterialModel {
            Name = material.Name,
            Description = material.Description
        });

        return CreatedAtRoute("GetMaterialById", new { id = created.Id }, created);
    }

    [HttpPut("{id}", Name = "UpdateMaterial")]
    public IActionResult UpdateMaterial(int id, [FromBody] MaterialModel material) {
        var existing = _service.GetById(id);
        if (existing == null) {
            return NotFound();
        }

        var validation = _validator.Validate(material);
        if (!validation.IsValid) {
            return BadRequest(string.Join(" ", validation.Errors.Select(e => e.ErrorMessage)));
        }

        existing.Name = material.Name;
        existing.Description = material.Description;
        _service.Update(existing);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id) {
        return Ok(_service.Delete(id));
    }
}