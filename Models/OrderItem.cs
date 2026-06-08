namespace PhotoSalonIS.Models
{
    public class OrderItem
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public decimal Subtotal => Quantity * Price;
    }
}