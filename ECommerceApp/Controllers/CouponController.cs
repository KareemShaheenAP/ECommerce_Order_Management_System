using ECommerceOrderManagementData;
using ECommerceOrderManagementData.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class CouponController : ControllerBase
    {
        [HttpDelete("{couponId}")]
        public IActionResult DeleteCoupon(int couponId)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var Coupon = eCommerceDBContex.Coupons.Find(couponId);
            if (Coupon == null)
            {
                return NotFound();
            }

            var ordersWithCoupon = eCommerceDBContex.Orders.Where(o => o.CouponId == couponId).ToList();
            if (ordersWithCoupon.Any()) 
            {
                return StatusCode(StatusCodes.Status406NotAcceptable);
            }

            eCommerceDBContex.Coupons.Remove(Coupon);

            eCommerceDBContex.SaveChanges();
            return NoContent();
        }

        [HttpPut("ValidateCoupon/{couponCode}")]
        public IActionResult ValidateCoupon(string couponCode)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var Coupon = eCommerceDBContex.Coupons.Where(c => c.Code == couponCode).FirstOrDefault();
            if (Coupon == null)
            {
                return NotFound();
            }

            if (!Coupon.IsActive)
            {
                return BadRequest();
            }

            if (Coupon.ExpiryDate < DateTime.UtcNow) 
            {
                return BadRequest();
            }

            return Ok(Coupon.Code + "  " + Coupon.DiscountPercentage);
        }
    }
}
