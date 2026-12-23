using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using PcPartsProduction.Commands;
using PcPartsProduction.Data;
using PcPartsProduction.Models;

namespace PcPartsProduction.ViewModels.Pages
{
    public class PresetItemVM : ViewModelBase
    {
        public string ComponentName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public Component? Component { get; set; }
    }

    public class OrdersViewModel : ViewModelBase
    {
        private readonly ApplicationContext _db;
        public ObservableCollection<ProductionOrder> Orders { get; } = new();
        public ObservableCollection<Component> AvailableComponents { get; } = new();
        public ObservableCollection<string> PresetNames { get; } = new();
        public ObservableCollection<string> CustomerTypes { get; } = new() { "Частное лицо", "Юр. лицо" };
        public ObservableCollection<string> Statuses { get; } = new() { "В работе", "Предзаказ", "Завершён", "Отменён" };
        public ObservableCollection<PresetItemVM> PresetItems { get; } = new();

        private string _selectedPreset = string.Empty;
        public string SelectedPreset { get => _selectedPreset; set { if (SetProperty(ref _selectedPreset, value)) LoadPresetItems(); } }

        private string _newPresetName = string.Empty;
        public string NewPresetName { get => _newPresetName; set => SetProperty(ref _newPresetName, value); }

        private string _customerName = string.Empty;
        public string CustomerName { get => _customerName; set => SetProperty(ref _customerName, value); }

        private string _executorName = string.Empty;
        public string ExecutorName { get => _executorName; set => SetProperty(ref _executorName, value); }

        private string _selectedCustomerType = "Частное лицо";
        public string SelectedCustomerType { get => _selectedCustomerType; set => SetProperty(ref _selectedCustomerType, value); }

        private string _selectedStatus = "В работе";
        public string SelectedStatus { get => _selectedStatus; set => SetProperty(ref _selectedStatus, value); }

        private DateTime? _preOrderDate = DateTime.Now.AddDays(7);
        public DateTime? PreOrderDate { get => _preOrderDate; set => SetProperty(ref _preOrderDate, value); }

        public ICommand CreateOrderCommand { get; }
        public ICommand CompleteCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand RepeatOrderCommand { get; }
        public ICommand EditPresetCommand { get; }
        public ICommand SaveAsNewPresetCommand { get; }
        public ICommand DeletePresetCommand { get; }
        public ICommand SavePresetCommand { get; }
        public ICommand ResetPresetCommand { get; }

        public OrdersViewModel(ApplicationContext db)
        {
            _db = db;
            LoadComponents();
            LoadPresets();
            Load();

            CreateOrderCommand = new RelayCommand(_ => CreateOrder(),
                _ => !string.IsNullOrWhiteSpace(CustomerName) && PresetItems.Any());

            CompleteCommand = new RelayCommand(obj => Complete(obj as ProductionOrder),
                obj => obj is ProductionOrder po && po.Status != OrderStatus.Completed && po.Status != OrderStatus.Cancelled);

            CancelCommand = new RelayCommand(obj => Cancel(obj as ProductionOrder),
                obj => obj is ProductionOrder po && po.Status != OrderStatus.Completed && po.Status != OrderStatus.Cancelled);

            RepeatOrderCommand = new RelayCommand(obj => RepeatOrder(obj as ProductionOrder),
                obj => obj is ProductionOrder);

            EditPresetCommand = new RelayCommand(_ => EditPreset());

            SaveAsNewPresetCommand = new RelayCommand(_ => SaveAsNewPreset(),
                _ => !string.IsNullOrWhiteSpace(NewPresetName) && PresetItems.Any());

            DeletePresetCommand = new RelayCommand(_ => DeletePreset(),
                _ => !string.IsNullOrWhiteSpace(SelectedPreset));

            SavePresetCommand = new RelayCommand(_ => SavePreset(),
                _ => !string.IsNullOrWhiteSpace(SelectedPreset) && PresetItems.Any());

            ResetPresetCommand = new RelayCommand(_ => LoadPresetItems());
        }

        private void LoadComponents()
        {
            AvailableComponents.Clear();
            foreach (var c in _db.Components.AsNoTracking().ToList())
                AvailableComponents.Add(c);
        }

        private void LoadPresets()
        {
            // Если пресетов в БД нет — создаём базовые
            if (!_db.Presets.Any())
            {
                var gaming = new Preset { Name = "Игровой ПК" };
                gaming.Items.Add(new PresetItem { ComponentId = 1, Quantity = 1 });
                gaming.Items.Add(new PresetItem { ComponentId = 2, Quantity = 1 });
                gaming.Items.Add(new PresetItem { ComponentId = 3, Quantity = 1 });
                gaming.Items.Add(new PresetItem { ComponentId = 4, Quantity = 1 });

                var office = new Preset { Name = "Офисный ПК" };
                office.Items.Add(new PresetItem { ComponentId = 5, Quantity = 1 });
                office.Items.Add(new PresetItem { ComponentId = 3, Quantity = 1 });
                office.Items.Add(new PresetItem { ComponentId = 4, Quantity = 1 });

                _db.Presets.AddRange(gaming, office);
                _db.SaveChanges();
            }

            PresetNames.Clear();
            foreach (var p in _db.Presets.AsNoTracking().OrderBy(p => p.Name).ToList())
                PresetNames.Add(p.Name);

            if (PresetNames.Count > 0 && string.IsNullOrEmpty(SelectedPreset))
                SelectedPreset = PresetNames[0];
        }

        private void Load()
        {
            Orders.Clear();
            foreach (var o in _db.ProductionOrders.Include(o => o.Items).ThenInclude(i => i.Component)
                        .AsNoTracking().OrderByDescending(o => o.StartDate).ToList())
                Orders.Add(o);
        }

        private void LoadPresetItems()
        {
            PresetItems.Clear();
            if (string.IsNullOrWhiteSpace(SelectedPreset)) return;

            var preset = _db.Presets
                .Include(p => p.Items).ThenInclude(i => i.Component)
                .AsNoTracking()
                .FirstOrDefault(p => p.Name == SelectedPreset);

            if (preset == null) return;

            foreach (var item in preset.Items)
                PresetItems.Add(new PresetItemVM
                {
                    ComponentName = item.Component?.Name ?? "",
                    Quantity = item.Quantity,
                    Component = item.Component
                });
        }

        private void SaveAsNewPreset()
        {
            if (string.IsNullOrWhiteSpace(NewPresetName))
            {
                MessageBox.Show("Введите название пресета");
                return;
            }
            if (_db.Presets.Any(p => p.Name == NewPresetName))
            {
                MessageBox.Show("Пресет с таким именем уже есть");
                return;
            }

            var preset = new Preset { Name = NewPresetName };
            foreach (var p in PresetItems.Where(x => x.Component != null))
            {
                preset.Items.Add(new PresetItem
                {
                    ComponentId = p.Component!.Id,
                    Quantity = p.Quantity
                });
            }

            _db.Presets.Add(preset);
            _db.SaveChanges();

            NewPresetName = string.Empty;
            LoadPresets();
            SelectedPreset = preset.Name;
            MessageBox.Show("Новый пресет создан");
        }

        private void SavePreset()
        {
            if (string.IsNullOrWhiteSpace(SelectedPreset)) return;
            var preset = _db.Presets.Include(p => p.Items).FirstOrDefault(p => p.Name == SelectedPreset);
            if (preset == null) return;

            _db.PresetItems.RemoveRange(preset.Items);
            preset.Items.Clear();

            foreach (var p in PresetItems.Where(x => x.Component != null))
            {
                preset.Items.Add(new PresetItem
                {
                    ComponentId = p.Component!.Id,
                    Quantity = p.Quantity
                });
            }
            _db.SaveChanges();
            MessageBox.Show("Пресет сохранён");
        }

        private void DeletePreset()
        {
            if (string.IsNullOrWhiteSpace(SelectedPreset)) return;
            if (MessageBox.Show($"Удалить пресет «{SelectedPreset}»?", "Подтверждение",
                    MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            var preset = _db.Presets.Include(p => p.Items).FirstOrDefault(p => p.Name == SelectedPreset);
            if (preset == null) return;

            _db.Presets.Remove(preset);
            _db.SaveChanges();

            SelectedPreset = string.Empty;
            LoadPresets();
        }

        private void CreateOrder()
        {
            var order = new ProductionOrder
            {
                CustomerName = CustomerName,
                CustomerType = SelectedCustomerType == "Юр. лицо" ? CustomerType.LegalEntity : CustomerType.PrivatePerson,
                ExecutorName = ExecutorName,
                StartDate = DateTime.Now,
                Status = SelectedStatus switch
                {
                    "Предзаказ" => OrderStatus.PreOrder,
                    "Завершён" => OrderStatus.Completed,
                    "Отменён" => OrderStatus.Cancelled,
                    _ => OrderStatus.InWork
                },
                PreOrderDate = SelectedStatus == "Предзаказ" ? PreOrderDate : null
            };

            foreach (var p in PresetItems.Where(p => p.Component != null))
            {
                order.Items.Add(new OrderItem { ComponentId = p.Component!.Id, Quantity = p.Quantity });
                var dbComp = _db.Components.Find(p.Component.Id);
                if (dbComp != null) dbComp.StockQuantity = Math.Max(0, dbComp.StockQuantity - p.Quantity);
            }

            _db.ProductionOrders.Add(order);
            _db.SaveChanges();

            CustomerName = string.Empty; ExecutorName = string.Empty;
            Load(); LoadComponents();
            LoadPresetItems();
        }

        private void Complete(ProductionOrder? order)
        {
            if (order == null) return;
            var e = _db.ProductionOrders.Find(order.Id);
            if (e == null) return;
            e.Status = OrderStatus.Completed; e.EndDate = DateTime.Now;
            _db.SaveChanges(); Load();
        }

        private void Cancel(ProductionOrder? order)
        {
            if (order == null) return;
            var e = _db.ProductionOrders.Find(order.Id);
            if (e == null) return;
            e.Status = OrderStatus.Cancelled; e.EndDate = DateTime.Now;
            _db.SaveChanges(); Load();
        }

        private void RepeatOrder(ProductionOrder? order)
        {
            if (order == null) return;
            CustomerName = order.CustomerName;
            ExecutorName = order.ExecutorName;
            SelectedCustomerType = order.CustomerType == CustomerType.LegalEntity ? "Юр. лицо" : "Частное лицо";
            SelectedStatus = "В работе";
            PresetItems.Clear();
            foreach (var item in order.Items)
                PresetItems.Add(new PresetItemVM
                {
                    ComponentName = item.Component?.Name ?? "",
                    Quantity = item.Quantity,
                    Component = item.Component
                });
        }

        private void EditPreset()
        {
            if (PresetItems.Count == 0)
            {
                MessageBox.Show("Сначала выберите пресет");
                return;
            }
            var dlg = new Views.EditPresetWindow(PresetItems, AvailableComponents);
            dlg.ShowDialog();
        }
    }
}