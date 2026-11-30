using ECommerceApp.DTOs;
using ECommerceOrderManagementData;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CategoryController : ControllerBase
    {
        [HttpGet("GetAllCategories")]
        public IActionResult GetAllCategories()
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var listOfCategories = eCommerceDBContex.Categories.Select(p => new CategoryDto()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description
            }).ToList();
            return Ok(listOfCategories);
        }
        [HttpGet("GetCategoryById/{id}")]
        public IActionResult GetCategoryById(int id)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var category = eCommerceDBContex.Categories.Where(p => p.Id == id).Select(p => new CategoryDto()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description
            }).FirstOrDefault();
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

    }
}
