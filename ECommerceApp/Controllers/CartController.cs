using ECommerceApp.DTOs.Cart;
using ECommerceOrderManagementData;
using ECommerceOrderManagementData.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CartController : ControllerBase
    {
        [HttpGet("GetCustomerCart/{customerId}")]
        public IActionResult GetCustomerCart(int customerId)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var customerCartItems = eCommerceDBContex.CartItems.Where(c => c.Cart.CustomerId == customerId).Select(ci => new GetCustomerCartDto()
            {
                Id = ci.Id,
                CustomerName = ci.Cart.Customer.FullName,
                ProductName = ci.Product.Name,
                ProductDesc = ci.Product.Description,
                ProductPrice = ci.Product.Price,
                CartItemQty = ci.Quantity,
                CreatedAt = ci.CreatedAt
            }).ToList();
            return Ok(customerCartItems);
        }

        [HttpGet("GetCartTotalPrice/{customerId}")]
        public IActionResult GetCartTotalPrice(int customerId)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var customerCartItems = eCommerceDBContex.CartItems.Where(c => c.Cart.CustomerId == customerId).Select(ci => new GetCartTotalPriceDto()
            {
                Id = ci.Id,
                ProductPrice = ci.Product.Price,
                CartItemQty = ci.Quantity
            }).ToList();
            decimal totalPrice = 0;
            foreach (var item in customerCartItems) 
            {
                totalPrice += item.CartItemQty * item.ProductPrice;
            }
            return Ok("Total Price is " + totalPrice);
        }

        [HttpPost("AddItem/{customerId}")]
        public IActionResult AddProductToCart(int customerId, AddProductToCartDto addItem)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var cartId = eCommerceDBContex.Carts.Where(c => c.CustomerId == customerId).FirstOrDefault();
            if (cartId == null) 
            {
                return BadRequest("No Cart Available");
            }
            var customerCartItems = eCommerceDBContex.CartItems.Where(c => c.Cart.CustomerId == customerId && c.CartId == cartId.Id && c.ProductId == addItem.ProductId).FirstOrDefault();
            if (customerCartItems == null) 
            {
                // Add Product
                eCommerceDBContex.CartItems.Add(new CartItems
                {
                    Quantity = addItem.ItemQty,
                    CartId = cartId.Id,
                    ProductId = addItem.ProductId,
                });

                eCommerceDBContex.SaveChanges();

                return StatusCode(StatusCodes.Status201Created);
            } 
            else 
            {
                customerCartItems.Quantity += addItem.ItemQty;

                eCommerceDBContex.SaveChanges();
                return NoContent();
            }
        }

        [HttpDelete("ClearCart/{customerId}")]
        public IActionResult ClearCart(int customerId)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var cartId = eCommerceDBContex.Carts.Where(c => c.CustomerId == customerId).FirstOrDefault();
            if (cartId == null)
            {
                return BadRequest("No Cart Available");
            }
            var customerCartItems = eCommerceDBContex.CartItems.Where(c => c.Cart.CustomerId == customerId && c.CartId == cartId.Id).ToList();
            if (customerCartItems.Count > 0)
            {
                foreach (var item in customerCartItems)
                {
                    eCommerceDBContex.Remove(item);
                }
                eCommerceDBContex.SaveChanges();
            }
            return NoContent();
        }

        [HttpPut("UpdateProductQty/{customerId}")]
        public IActionResult UpdateProductQty(int customerId, AddProductToCartDto addItem)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var cartId = eCommerceDBContex.Carts.Where(c => c.CustomerId == customerId).FirstOrDefault();
            if (cartId == null)
            {
                return BadRequest("No Cart Available");
            }
            var customerCartItems = eCommerceDBContex.CartItems.Where(c => c.Cart.CustomerId == customerId && c.CartId == cartId.Id && c.ProductId == addItem.ProductId).FirstOrDefault();
            if (customerCartItems == null)
            {
                return BadRequest();
            } else
            {
                customerCartItems.Quantity += addItem.ItemQty;

                eCommerceDBContex.SaveChanges();
                return NoContent();
            }      
        }

        [HttpDelete("RemoveItem/{customerId}")]
        public IActionResult RemoveItem(int customerId,int productId)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var cartId = eCommerceDBContex.Carts.Where(c => c.CustomerId == customerId).FirstOrDefault();
            if (cartId == null)
            {
                return BadRequest("No Cart Available");
            }
            var customerCartItems = eCommerceDBContex.CartItems.Where(c => c.Cart.CustomerId == customerId && c.CartId == cartId.Id && c.ProductId == productId).ToList();
            if (customerCartItems.Count > 0)
            {
                foreach (var item in customerCartItems)
                {
                    eCommerceDBContex.Remove(item);
                }
                eCommerceDBContex.SaveChanges();
            }
            return NoContent();
        }
    }
}
