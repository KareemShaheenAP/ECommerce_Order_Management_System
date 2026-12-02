using ECommerceApp.DTOs.Order;
using ECommerceOrderManagementData;
using ECommerceOrderManagementData.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceApp.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class OrderController : ControllerBase
    {
        [HttpGet("GetCustomerOrders/{customerId}")]
        public IActionResult GetCustomerOrders(int customerId)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var customerOrders = eCommerceDBContex.Orders.Where(o => o.CustomerId == customerId).Select(o => new GetCustomerOrdersDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                Status = o.Status.ToString(),
                TotalAmount = o.TotalAmount,
                CustomerId = customerId,
                CustomerName = o.Customer.FullName
            }).ToList();

            return Ok(customerOrders);
        }
        [HttpPut("CancelOrder")]
        public IActionResult CancelPendingOrder()
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var orderItem = eCommerceDBContex.Orders.Where(o => o.Status == OrderStatus.Pending).ToList();
            foreach (var item in orderItem)
            {
                item.Status = OrderStatus.Canceled;
            }
            eCommerceDBContex.SaveChanges();
            return NoContent();
        }
        [HttpGet("GetCurrentStatus/{id}")]
        public IActionResult GetCurrentStatus(int id)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var orderItem = eCommerceDBContex.Orders.Where(o => o.Id == id).Select(o => new GetOrderStatusDto()
            {
                CurrentStatus = o.Status.ToString()
            }).ToList();

            return Ok(orderItem);
        }
        [HttpGet("GetAllOrders")]
        public IActionResult GetAllOrders()
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var orderItems = eCommerceDBContex.Orders.Select(o => new GetAllOrdersDto()
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                Status = o.Status.ToString(),
                TotalAmount = o.TotalAmount,
                CustomerId = o.CustomerId,
                CouponId = o.CouponId
            }).ToList();

            return Ok(orderItems);
        }
        [HttpGet("GetOrderById/{id}")]
        public IActionResult GetOrderById(int id)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var orderDetails = eCommerceDBContex.Orders.Where(o => o.Id == id).Select(o => new GetOrderByIdDto()
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                Status = o.Status.ToString(),
                TotalAmount = o.TotalAmount,
                CustomerName = o.Customer.FullName,
                CouponCode = o.Coupon.Code,
                OrderItems = o.OrderItems
            }).FirstOrDefault();
            if (orderDetails == null)
            {
                return NotFound();
            }
            return Ok(orderDetails);
        }
        // Create Order (Large Req)

        //
        [HttpPut("UpdateOrderStatus/{orderId}")]
        public IActionResult UpdateOrderStatus(int orderId,[FromBody] int statusValue)
        {
            using ECommerceDBContex eCommerceDBContex = new ECommerceDBContex();
            var order = eCommerceDBContex.Orders.Find(orderId);
            if (order == null) 
            {
                return NotFound();
            }
            if (statusValue > 2)
            {
                return StatusCode(StatusCodes.Status406NotAcceptable);
            }
            order.Status = (OrderStatus)statusValue;
            eCommerceDBContex.SaveChanges();
            return NoContent();
        }
    }
}
