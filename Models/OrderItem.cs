using System;
using System.Collections.Generic;
using System.Text;

namespace PcPartsProduction.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public int ProductionOrderId { get; set; }
        public ProductionOrder? ProductionOrder { get; set; }
        public int ComponentId { get; set; }
        public Component? Component { get; set; }
        public decimal TotalCost => Component != null ? Component.FinalCost * Quantity : 0;
    }
}