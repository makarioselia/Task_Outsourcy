using Models.Enum;

namespace DTOS
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public OrderStatus Status { get; set; }
        public double TotalPrice { get; set; }
        public List<int> ProductIds { get; set; } = new();
    }
}
