using System.Collections.Generic;

namespace PcPartsProduction.Models
{
    public class Preset
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<PresetItem> Items { get; set; } = new List<PresetItem>();
    }

    public class PresetItem
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public int PresetId { get; set; }
        public Preset? Preset { get; set; }
        public int ComponentId { get; set; }
        public Component? Component { get; set; }
    }
}