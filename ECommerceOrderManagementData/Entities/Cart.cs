using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceOrderManagementData.Entities
{
    [Index(nameof(CustomerId), IsUnique = true)]
    public class Cart : BaseEntity
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }
        public ICollection<CartItems> CartItems { get; set; } = new List<CartItems>();
    }
}
