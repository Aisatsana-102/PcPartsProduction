using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using PcPartsProduction.Models;
using PcPartsProduction.ViewModels.Pages;

namespace PcPartsProduction.Views
{
    public partial class EditPresetWindow : Window
    {
        private readonly ObservableCollection<PresetItemVM> _items;
        private readonly ObservableCollection<Component> _components;

        public EditPresetWindow(ObservableCollection<PresetItemVM> items,
                                ObservableCollection<Component> components)
        {
            InitializeComponent();
            _items = items;
            _components = components;

            GridItems.ItemsSource = _items;
            ComboComponent.ItemsSource = _components;
            if (_components.Count > 0) ComboComponent.SelectedIndex = 0;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (ComboComponent.SelectedItem is not Component comp)
            {
                MessageBox.Show("Выберите комплектующее");
                return;
            }
            if (!int.TryParse(TxtQty.Text, out var qty) || qty <= 0)
            {
                MessageBox.Show("Введите количество > 0");
                return;
            }

            var existing = _items.FirstOrDefault(x => x.Component?.Id == comp.Id);
            if (existing != null)
            {
                existing.Quantity += qty;
                GridItems.Items.Refresh();
            }
            else
            {
                _items.Add(new PresetItemVM
                {
                    ComponentName = comp.Name,
                    Quantity = qty,
                    Component = comp
                });
            }
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (GridItems.SelectedItem is PresetItemVM item)
                _items.Remove(item);
            else
                MessageBox.Show("Выберите позицию в таблице");
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in _items)
                if (item.Component != null)
                    item.ComponentName = item.Component.Name;

            Close();
        }
    }
}