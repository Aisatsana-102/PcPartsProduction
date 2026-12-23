using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using PcPartsProduction.Data;
using PcPartsProduction.Models;

namespace PcPartsProduction.ViewModels.Pages
{
    public class StatsViewModel : ViewModelBase
    {
        // Строка статистики по комплектующему
        public class ComponentStat
        {
            public string Name { get; set; } = string.Empty;
            public string Month { get; set; } = string.Empty;
            public int Orders { get; set; }
            public int Units { get; set; }
            public decimal Sum { get; set; }
            public double BarHeight { get; set; }
            public string Status { get; set; } = string.Empty;
        }

        private readonly ApplicationContext _db;
        private List<ComponentStat> _all = new();

        public ObservableCollection<ComponentStat> Rows { get; } = new();

        // --- Поиск ---
        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set { if (SetProperty(ref _searchText, value)) ApplyFilter(); }
        }

        // --- Фильтр по месяцу ---
        private string _filterMonth = "Все";
        public string FilterMonth
        {
            get => _filterMonth;
            set { if (SetProperty(ref _filterMonth, value)) ApplyFilter(); }
        }
        public ObservableCollection<string> MonthOptions { get; } = new() { "Все" };

        // --- Фильтр по статусу ---
        private string _filterStatus = "Все";
        public string FilterStatus
        {
            get => _filterStatus;
            set { if (SetProperty(ref _filterStatus, value)) ApplyFilter(); }
        }
        public ObservableCollection<string> StatusOptions { get; } =
            new() { "Все", "В работе", "Предзаказ", "Завершён", "Отменён" };

        // --- Сортировка ---
        private string _sortBy = "Месяц";
        public string SortBy
        {
            get => _sortBy;
            set { if (SetProperty(ref _sortBy, value)) ApplyFilter(); }
        }
        public ObservableCollection<string> SortOptions { get; } =
            new() { "Месяц", "Сумма ↑", "Сумма ↓", "Заказов ↑", "Заказов ↓", "Штук ↑", "Штук ↓", "Название" };

        // --- Сводка ---
        public decimal GrandTotal { get; private set; }
        public int TotalOrders { get; private set; }
        public int CompletedOrders { get; private set; }

        public StatsViewModel(ApplicationContext db)
        {
            _db = db;
            LoadData();
            ApplyFilter();
            OnPropertyChanged(nameof(GrandTotal));
            OnPropertyChanged(nameof(TotalOrders));
            OnPropertyChanged(nameof(CompletedOrders));
        }

        private void LoadData()
        {
            var orders = _db.ProductionOrders
                .Include(o => o.Items).ThenInclude(i => i.Component)
                .AsNoTracking()
                .ToList();

            TotalOrders = orders.Count;
            CompletedOrders = orders.Count(o => o.Status == OrderStatus.Completed);
            GrandTotal = orders.Sum(o => o.TotalCost);

            // Группировка: комплектующее + месяц
            var list = new List<ComponentStat>();
            foreach (var o in orders)
            {
                var month = $"{o.StartDate.Month:00}.{o.StartDate.Year}";
                foreach (var item in o.Items)
                {
                    if (item.Component == null) continue;
                    list.Add(new ComponentStat
                    {
                        Name = item.Component.Name,
                        Month = month,
                        Orders = 1,
                        Units = item.Quantity,
                        Sum = item.TotalCost,
                        Status = o.StatusText
                    });
                }
            }

            // Схлопываем одинаковые (Name + Month + Status)
            _all = list
                .GroupBy(x => new { x.Name, x.Month, x.Status })
                .Select(g => new ComponentStat
                {
                    Name = g.Key.Name,
                    Month = g.Key.Month,
                    Status = g.Key.Status,
                    Orders = g.Count(),
                    Units = g.Sum(x => x.Units),
                    Sum = g.Sum(x => x.Sum)
                })
                .ToList();

            // Заполняем список месяцев для фильтра
            MonthOptions.Clear();
            MonthOptions.Add("Все");
            foreach (var m in _all.Select(x => x.Month).Distinct().OrderBy(x => x))
                MonthOptions.Add(m);

            // Высота столбцов гистограммы
            var maxSum = _all.Count > 0 ? _all.Max(x => x.Sum) : 1;
            foreach (var r in _all)
                r.BarHeight = (double)(r.Sum / maxSum * 150);
        }

        private void ApplyFilter()
        {
            IEnumerable<ComponentStat> q = _all;

            // Поиск по названию комплектующего
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var s = SearchText.ToLower();
                q = q.Where(x => x.Name.ToLower().Contains(s));
            }

            // Фильтр по месяцу
            if (FilterMonth != "Все")
                q = q.Where(x => x.Month == FilterMonth);

            // Фильтр по статусу
            if (FilterStatus != "Все")
                q = q.Where(x => x.Status == FilterStatus);

            // Сортировка
            q = SortBy switch
            {
                "Сумма ↑" => q.OrderBy(x => x.Sum),
                "Сумма ↓" => q.OrderByDescending(x => x.Sum),
                "Заказов ↑" => q.OrderBy(x => x.Orders),
                "Заказов ↓" => q.OrderByDescending(x => x.Orders),
                "Штук ↑" => q.OrderBy(x => x.Units),
                "Штук ↓" => q.OrderByDescending(x => x.Units),
                "Название" => q.OrderBy(x => x.Name),
                _ => q.OrderBy(x => x.Month).ThenBy(x => x.Name)
            };

            Rows.Clear();
            foreach (var r in q) Rows.Add(r);
        }
    }
}