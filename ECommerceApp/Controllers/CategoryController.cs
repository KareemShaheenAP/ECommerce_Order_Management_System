using ECommerceApp.DTOs.Category;
using ECommerceApp.DTOs.Product;
using ECommerceOrderManagementData;
using ECommerceOrderManagementData.Entities;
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
            var listOfCategories = eCommerceDBContex.Categories.Select(p => new GetCategoryDto()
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
            var category = eCommerceDBContex.Categories.Where(p => p.Id == id).Select(p => new GetCategoryDto()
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
        [HttpPost("CreateCategory")]
        public IActionResult CreateCategory(CreateCategoryDto category)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            eCommerceDBContex.Categories.Add(new Category
            {
                Name = category.Name,
                Description = category.Description
            });

            eCommerceDBContex.SaveChanges();
            return StatusCode(StatusCodes.Status201Created);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateCategory(int id, UpdateCategoryDto updateCategory)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var category = eCommerceDBContex.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            category.Name = updateCategory.Name;
            category.Description = updateCategory.Description;

            eCommerceDBContex.SaveChanges();
            return NoContent();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var category = eCommerceDBContex.Categories.Find(id);
            if (category == null)
            {
                return NotFound();
            }
            eCommerceDBContex.Categories.Remove(category);
            eCommerceDBContex.SaveChanges();
            return NoContent();
        }
    }
}
