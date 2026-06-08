using System;
using System.Collections.Generic;
using System.Linq;

namespace PhotoSalonIS.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }          // ← можно оставить set
        public string Status { get; set; } = "Новый";
        public string Notes { get; set; } = string.Empty;

        public List<OrderItem> Items { get; set; } = new();

        public void CalculateTotal()
        {
            Total = Items?.Sum(i => i.Quantity * i.Price) ?? 0;
        }
    }
}