using System;

namespace PhotoSalonIS.Models
{
    /// <summary>
    /// Плоская модель строки отчёта (одна услуга в заказе)
    /// </summary>
    public class OrderReportItem
    {
        public DateTime OrderDate { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal { get; set; }
    }
}