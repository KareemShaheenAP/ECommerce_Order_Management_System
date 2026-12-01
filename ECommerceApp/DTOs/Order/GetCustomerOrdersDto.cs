using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.DTOs.Order
{
    public class GetCustomerOrdersDto
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }

    }
}
