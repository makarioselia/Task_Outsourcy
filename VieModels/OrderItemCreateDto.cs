
namespace DTOS
{
    public class OrderItemCreateDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
