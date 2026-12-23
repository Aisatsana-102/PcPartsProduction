using System.Collections.Generic;
namespace PcPartsProduction.Models
{
    public class Component
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal BaseCost { get; set; }
        public decimal DefectRate { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActual { get; set; } = true;
        public string Status { get; set; } = "В производстве";
        public decimal FinalCost => BaseCost * (1 + DefectRate);
        public int ComponentTypeId { get; set; }
        public ComponentType? ComponentType { get; set; }
        public ICollection<ProductionOrder> Orders { get; set; } = new List<ProductionOrder>();
    }
}