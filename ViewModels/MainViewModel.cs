using System.Windows.Input;
using PcPartsProduction.Commands;
using PcPartsProduction.Data;
using PcPartsProduction.ViewModels.Pages;

namespace PcPartsProduction.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly ApplicationContext _db = new ApplicationContext();

        private ViewModelBase _currentViewModel;
        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set => SetProperty(ref _currentViewModel, value);
        }

        public ICommand ShowComponentsCommand { get; }
        public ICommand ShowOrdersCommand { get; }
        public ICommand ShowStatsCommand { get; }

        public MainViewModel()
        {
            CurrentViewModel = new ComponentsViewModel(_db);

            ShowComponentsCommand = new RelayCommand(_ => CurrentViewModel = new ComponentsViewModel(_db));
            ShowOrdersCommand = new RelayCommand(_ => CurrentViewModel = new OrdersViewModel(_db));
            ShowStatsCommand = new RelayCommand(_ => CurrentViewModel = new StatsViewModel(_db));
        }
    }
}