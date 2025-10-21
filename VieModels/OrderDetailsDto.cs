using Models.Enum;

namespace DTOS
{
    public class OrderDetailsDto
    {
        public int Id { get; set; }
        public required string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public double TotalPrice { get; set; }
        public int NumberOfProducts { get; set; }

        public List<OrderItemDto> Items { get; set; } = new();
    }
}
