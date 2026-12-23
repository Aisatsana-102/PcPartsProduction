using System.Collections.Generic;

namespace PcPartsProduction.Models
{
    public class ComponentType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Component> Components { get; set; } = new List<Component>();
    }
}