using ECommerceOrderManagementData.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ECommerceApp.DTOs.Cart
{
    public class GetCustomerCartDto
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public string ProductDesc { get; set; }
        public decimal ProductPrice { get; set; }
        public int CartItemQty { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
