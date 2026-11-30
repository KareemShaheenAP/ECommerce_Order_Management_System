using ECommerceApp.DTOs;
using ECommerceOrderManagementData;
using ECommerceOrderManagementData.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductController : ControllerBase
    {
        [HttpGet("GetAllProducts")]
        public IActionResult GetAllProducts()
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var listOfProducts = eCommerceDBContex.Products.Select(p => new ProductDto()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                StockQuantity = p.StockQuantity
            }).ToList();
            return Ok(listOfProducts);
        }

        [HttpGet("GetProductById/{id}")]
        public IActionResult GetProductById(int id)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var product = eCommerceDBContex.Products.Where(p => p.Id == id).Select(p => new ProductDto()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                StockQuantity = p.StockQuantity
            }).FirstOrDefault();
            if (product == null) 
            {
                return NotFound();
            }
            return Ok(product);
        }

        [HttpGet("GetProductByName")]
        public IActionResult GetProductByName(string name)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var productsByName = eCommerceDBContex.Products.Where(p => p.Name.Contains(name)).Select(p => new ProductDto()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                StockQuantity = p.StockQuantity
            }).ToList();

            return Ok(productsByName);
        }

        [HttpGet("GetProductByCategory/{categoryId}")]
        public IActionResult GetProductByCategory(int categoryId)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var productsByCategory = eCommerceDBContex.Products.Where(p => p.CategoryId == categoryId).Select(p => new ProductDto()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                StockQuantity = p.StockQuantity,
                CategoryName = p.Category.Name
            }).ToList();

            return Ok(productsByCategory);
        }

        [HttpGet("GetProductWithStock")]
        public IActionResult GetProductWithStock()
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var productsWithStock = eCommerceDBContex.Products.Where(p => p.StockQuantity > 0).Select(p => new ProductDto()
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                StockQuantity = p.StockQuantity
            }).ToList();

            return Ok(productsWithStock);
        }

    }
}
