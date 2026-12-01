using ECommerceOrderManagementData.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.DTOs.Order
{
    public class GetAllOrders
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public int CustomerId { get; set; }
        public int? CouponId { get; set; }
    }
}
