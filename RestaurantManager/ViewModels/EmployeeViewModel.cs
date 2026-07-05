using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks; 
using System.Windows.Input;
using RestaurantManager.BusinesslogicLayer;
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Helpers;
using RestaurantManager.Models;

namespace RestaurantManager.ViewModels
{
    public class EmployeeViewModel : BaseViewModel
    {
        private readonly OrderBLL _orderBll;
        private readonly DishBLL _dishBll;

        private ObservableCollection<Order> _allOrders = new();
        private ObservableCollection<Order> _activeOrders = new();
        private ObservableCollection<Dish> _lowStock = new();
        private Order? _selectedOrder;
        private string _selectedStatus = string.Empty;
        private bool _isBusy;
        private string _status = string.Empty;

        public ObservableCollection<Order> AllOrders { get => _allOrders; set => SetProperty(ref _allOrders, value); }
        public ObservableCollection<Order> ActiveOrders { get => _activeOrders; set => SetProperty(ref _activeOrders, value); }
        public ObservableCollection<Dish> LowStock { get => _lowStock; set => SetProperty(ref _lowStock, value); }

        public Order? SelectedOrder
        {
            get => _selectedOrder;
            set => SetProperty(ref _selectedOrder, value);
        }
        public string SelectedStatus
        {
            get => _selectedStatus;
            set => SetProperty(ref _selectedStatus, value);
        }
        public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }
        public string Status { get => _status; set => SetProperty(ref _status, value); }

        public List<string> Statuses { get; } = new()
        { "inregistrata", "se pregateste", "a plecat la client", "livrata", "anulata" };

        public ICommand LoadAllCommand { get; }
        public ICommand LoadActiveCommand { get; }
        public ICommand LoadLowStockCommand { get; }
        public ICommand UpdateStatusCommand { get; }

        public EmployeeViewModel()
        {
            var ctx = new RestaurantContext();

            _orderBll = new OrderBLL(new OrderDAL(ctx), new DishDAL(ctx), new MenuDAL(ctx));

            _dishBll = new DishBLL(new DishDAL(ctx));

            LoadAllCommand = new RelayCommand(async _ => await LoadAllAsync());
            LoadActiveCommand = new RelayCommand(async _ => await LoadActiveAsync());
            LoadLowStockCommand = new RelayCommand(async _ => await LoadLowStockAsync());
            UpdateStatusCommand = new RelayCommand(
                async _ => await UpdateStatusAsync(),
                _ => SelectedOrder != null && !string.IsNullOrEmpty(SelectedStatus));
        }

        private async Task LoadAllAsync()
        {
            IsBusy = true;
            AllOrders = new ObservableCollection<Order>(await _orderBll.GetAllAsync());
            IsBusy = false;
        }

        private async Task LoadActiveAsync()
        {
            IsBusy = true;
            ActiveOrders = new ObservableCollection<Order>(await _orderBll.GetActiveAsync());
            IsBusy = false;
        }

        private async Task LoadLowStockAsync()
        {
            IsBusy = true;
            var list = await _dishBll.GetLowStockAsync();
            LowStock = new ObservableCollection<Dish>(list);
            Status = $"{list.Count} preparate aproape de epuizare.";
            IsBusy = false;
        }

        private async Task UpdateStatusAsync()
        {
            if (SelectedOrder == null || string.IsNullOrEmpty(SelectedStatus)) return;
            IsBusy = true;

            await _orderBll.UpdateStatusAsync(SelectedOrder.Id, SelectedStatus);

            if (SelectedStatus == "livrata")
                await _orderBll.FinalizeDeliveryAsync(SelectedOrder);

            await LoadAllAsync();
            await LoadActiveAsync();
            Status = "Starea comenzii a fost actualizata.";
            SelectedOrder = null;
            SelectedStatus = string.Empty;
            IsBusy = false;
        }
    }
}