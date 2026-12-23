using Microsoft.EntityFrameworkCore;
using PcPartsProduction.Models;
using PcPartsProduction.ViewModels.Pages;

namespace PcPartsProduction.Data
{
    public class ApplicationContext : DbContext
    {
        public DbSet<Preset> Presets { get; set; }
        public DbSet<PresetItem> PresetItems { get; set; }
        public ApplicationContext() { }
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }
        public DbSet<ComponentType> ComponentTypes { get; set; }
        public DbSet<Component> Components { get; set; }
        public DbSet<ProductionOrder> ProductionOrders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlite("Data Source=pcparts.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<ComponentType>().HasData(
                new ComponentType { Id = 1, Name = "Процессор" },
                new ComponentType { Id = 2, Name = "Видеокарта" },
                new ComponentType { Id = 3, Name = "Материнская плата" },
                new ComponentType { Id = 4, Name = "Оперативная память" });

            modelBuilder.Entity<Component>().HasData(
                new Component { Id = 1, Name = "Intel Core i5-12400F", BaseCost = 15000, DefectRate = 0.03m, StockQuantity = 20, ComponentTypeId = 1 },
                new Component { Id = 2, Name = "RTX 3060", BaseCost = 35000, DefectRate = 0.02m, StockQuantity = 10, ComponentTypeId = 2 },
                new Component { Id = 3, Name = "Материнская плата B660", BaseCost = 9000, DefectRate = 0.04m, StockQuantity = 15, ComponentTypeId = 3 },
                new Component { Id = 4, Name = "Оперативная память 16GB DDR4", BaseCost = 5000, DefectRate = 0.01m, StockQuantity = 30, ComponentTypeId = 4 },
                new Component { Id = 5, Name = "Intel Core i5-12400K", BaseCost = 17000, DefectRate = 0.03m, StockQuantity = 15, ComponentTypeId = 1 }
 );
        }
    }
}