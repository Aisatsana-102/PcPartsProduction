using System;
using System.Collections.Generic;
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
    public class ComponentsViewModel : ViewModelBase
    {
        private readonly ApplicationContext _db;
        private List<Component> _all = new();

        public ObservableCollection<Component> Components { get; } = new();
        public ObservableCollection<ComponentType> Types { get; } = new();

        private string _searchText = string.Empty;
        public string SearchText { get => _searchText; set { if (SetProperty(ref _searchText, value)) ApplyFilter(); } }

        private ComponentType? _filterType;
        public ComponentType? FilterType { get => _filterType; set { if (SetProperty(ref _filterType, value)) ApplyFilter(); } }

        private string _filterStatus = "Все";
        public string FilterStatus { get => _filterStatus; set { if (SetProperty(ref _filterStatus, value)) ApplyFilter(); } }
        public ObservableCollection<string> StatusOptions { get; } = new() { "Все", "Актуальные", "Неактуальные" };

        private string _sortBy = "Название";
        public string SortBy { get => _sortBy; set { if (SetProperty(ref _sortBy, value)) ApplyFilter(); } }
        public ObservableCollection<string> SortOptions { get; } = new() { "Название", "Цена ↑", "Цена ↓", "Остаток ↑", "Остаток ↓" };

        private string _newName = string.Empty;
        public string NewName { get => _newName; set => SetProperty(ref _newName, value); }
        private string _newCost = string.Empty;
        public string NewCost { get => _newCost; set => SetProperty(ref _newCost, value); }
        private string _newDefect = "0.05";
        public string NewDefect { get => _newDefect; set => SetProperty(ref _newDefect, value); }
        private string _newStock = "10";
        public string NewStock { get => _newStock; set => SetProperty(ref _newStock, value); }
        private ComponentType? _selectedType;
        public ComponentType? SelectedType { get => _selectedType; set => SetProperty(ref _selectedType, value); }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ToggleActualCommand { get; }

        public ComponentsViewModel(ApplicationContext db)
        {
            _db = db;
            LoadTypes();
            LoadAll();
            AddCommand = new RelayCommand(_ => Add(), _ => !string.IsNullOrWhiteSpace(NewName) && SelectedType != null);
            DeleteCommand = new RelayCommand(obj => Delete(obj as Component), obj => obj is Component);
            ToggleActualCommand = new RelayCommand(obj => ToggleActual(obj as Component), obj => obj is Component);
        }

        private void LoadTypes()
        {
            Types.Clear();
            foreach (var t in _db.ComponentTypes.AsNoTracking().ToList()) Types.Add(t);
            if (Types.Count > 0) SelectedType = Types[0];
        }

        private void LoadAll()
        {
            _all = _db.Components.Include(c => c.ComponentType).AsNoTracking().ToList();
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            IEnumerable<Component> q = _all;
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var s = SearchText.ToLower();
                q = q.Where(c => c.Name.ToLower().Contains(s));
            }
            if (FilterType != null) q = q.Where(c => c.ComponentTypeId == FilterType.Id);
            if (FilterStatus == "Актуальные") q = q.Where(c => c.IsActual);
            else if (FilterStatus == "Неактуальные") q = q.Where(c => !c.IsActual);

            q = SortBy switch
            {
                "Цена ↑" => q.OrderBy(c => c.FinalCost),
                "Цена ↓" => q.OrderByDescending(c => c.FinalCost),
                "Остаток ↑" => q.OrderBy(c => c.StockQuantity),
                "Остаток ↓" => q.OrderByDescending(c => c.StockQuantity),
                _ => q.OrderBy(c => c.Name)
            };

            Components.Clear();
            foreach (var c in q) Components.Add(c);
        }

        private void Add()
        {
            decimal.TryParse(NewCost, out var cost);
            decimal.TryParse(NewDefect, out var defect);
            int.TryParse(NewStock, out var stock);
            if (cost <= 0) { MessageBox.Show("Введите корректную стоимость"); return; }
            _db.Components.Add(new Component
            {
                Name = NewName,
                BaseCost = cost,
                DefectRate = defect,
                StockQuantity = stock,
                ComponentTypeId = SelectedType!.Id
            });
            _db.SaveChanges();
            NewName = string.Empty; NewCost = string.Empty; NewDefect = "0.05"; NewStock = "10";
            LoadAll();
        }

        private void Delete(Component? c)
        {
            if (c == null) return;
            var entity = _db.Components.Include(x => x.Orders).FirstOrDefault(x => x.Id == c.Id);
            if (entity == null) return;
            if (entity.Orders.Any()) { MessageBox.Show("Нельзя удалить: есть связанные заказы."); return; }
            _db.Components.Remove(entity);
            _db.SaveChanges();
            LoadAll();
        }

        private void ToggleActual(Component? c)
        {
            if (c == null) return;
            var entity = _db.Components.Find(c.Id);
            if (entity == null) return;
            entity.IsActual = !entity.IsActual;
            _db.SaveChanges();
            LoadAll();
        }
    }
}