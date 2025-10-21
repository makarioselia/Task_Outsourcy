using Models.Enum;

namespace Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public double TotalPrice { get; set; }

        public OrderStatus Status { get; set; }


        public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new HashSet<OrderProduct>();

        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; }
    }
}
