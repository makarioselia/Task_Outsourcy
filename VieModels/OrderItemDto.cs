namespace DTOS
{
    // لعرض عنصر في تفاصيل الطلب مع السعر وقت الطلب
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public required string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtOrder { get; set; }
        public decimal LineTotal => PriceAtOrder * Quantity;
    }
}
