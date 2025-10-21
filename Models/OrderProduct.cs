namespace Models
{
    public class OrderProduct
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }

        public virtual Product Product { get; set; }
        public virtual Order Order { get; set; }

        public int Quantity { get; set; } = 1;
        public double PriceAtOrder { get; set; }
    }

}
