using System;
using System.Collections.Generic;
using System.Linq;

namespace PcPartsProduction.Models
{
    public class ProductionOrder
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public CustomerType CustomerType { get; set; } = CustomerType.PrivatePerson;
        public string ExecutorName { get; set; } = string.Empty;
        public DateTime StartDate { get; set; } = DateTime.Now;
        public DateTime? EndDate { get; set; }
        public DateTime? PreOrderDate { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.InWork;
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        public decimal TotalCost => Items.Sum(i => i.TotalCost);
        public int TotalUnits => Items.Sum(i => i.Quantity);

        public string StatusText => Status switch
        {
            OrderStatus.InWork => "В работе",
            OrderStatus.PreOrder => "Предзаказ",
            OrderStatus.Completed => "Завершён",
            OrderStatus.Cancelled => "Отменён",
            _ => "—"
        };

        public string CustomerTypeText => CustomerType == CustomerType.LegalEntity
            ? "Юр. лицо"
            : "Частное лицо";
    }
}