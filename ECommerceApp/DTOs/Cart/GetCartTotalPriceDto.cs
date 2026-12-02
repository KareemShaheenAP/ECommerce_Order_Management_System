namespace ECommerceApp.DTOs.Cart
{
    public class GetCartTotalPriceDto
    {
        public int Id { get; set; }
        public decimal ProductPrice { get; set; }
        public int CartItemQty { get; set; }
    }
}
