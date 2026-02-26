namespace YoutubersChai.Api.Domain.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int MenuItemId { get; set; }
        public MenuItem? MenuItem { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtTheTime { get; set; }

        // Foreign Key to Parent Order
        public int OrderId { get; set; }
        public Order? Order { get; set; }
    }
}
