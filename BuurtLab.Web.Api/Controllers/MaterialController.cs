using BuurtLab.Web.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace BuurtLab.Web.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MaterialController : ControllerBase
    {
        private static List<MaterialModel> _materialList { get; set; } = [];
        public MaterialController()
        {
            if (_materialList.Count > 0)
                return;

            _materialList.Add(new MaterialModel
            {
                Description = "Ik weet het niet",
                Id = 1,
                Name = "Computer"
            });
            _materialList.Add(new MaterialModel
            {
                Description = "Ik weet het",
                Id = 5,
                Name = "Printer"
            });
        }

        [HttpGet(Name = "GetAllMaterials")]
        public IActionResult GetAll()
        {
            return Ok(_materialList);
        }

        [HttpGet(Name = "GetById")]
        public IActionResult Get(int Id)
        {
            var responseModel = _materialList.FirstOrDefault(x => x.Id == Id);
            if (responseModel == null)
                return NotFound();

            return Ok(responseModel);
        }

        [HttpPost(Name = "CreateMaterial")]
        public IActionResult CreateMaterial([FromBody] MaterialCreateModel material)
        {
            var newMaterial = new MaterialModel
            {
                Id = _materialList.Max(x => x.Id) + 1,
                Name = material.Name,
                Description = material.Description
            };
            _materialList.Add(newMaterial);
            return Created($"/api/materials/{newMaterial.Id}", newMaterial);
        }

        [HttpPut("{id}", Name = "UpdateMaterial")]
        public IActionResult UpdateMaterial(int id, [FromBody] MaterialCreateModel material)
        {
            var existingMaterial = _materialList.FirstOrDefault(x => x.Id == id);
            if (existingMaterial == null)
                return NotFound();

            existingMaterial.Name = material.Name;
            existingMaterial.Description = material.Description;

            return NoContent();
        }


        [HttpDelete("{id}", Name = "DeleteMaterial")]
        public IActionResult DeleteMaterial(int id)
        {
            var existing = _materialList.FirstOrDefault(x => x.Id == id);
            if (existing == null)
                return NotFound();

            _materialList.Remove(existing);
            return NoContent();
        }


    }
}