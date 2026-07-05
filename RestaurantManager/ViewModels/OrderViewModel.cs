using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using RestaurantManager.BusinesslogicLayer;
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Helpers;
using RestaurantManager.Models;

namespace RestaurantManager.ViewModels
{
    public class OrderViewModel : BaseViewModel
    {
        private readonly OrderBLL _bll;

        private ObservableCollection<CartItemViewModel> _cart = new();
        private ObservableCollection<Order> _myOrders = new();
        private bool _isBusy;
        private string _status = string.Empty;

        public ObservableCollection<CartItemViewModel> Cart
        {
            get => _cart;
            set { SetProperty(ref _cart, value); OnPropertyChanged(nameof(CartTotal)); }
        }

        public ObservableCollection<Order> MyOrders
        {
            get => _myOrders;
            set => SetProperty(ref _myOrders, value);
        }

        public decimal CartTotal => Cart.Sum(i => i.Total);
        public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }
        public string Status { get => _status; set => SetProperty(ref _status, value); }

        public ICommand PlaceOrderCommand { get; }
        public ICommand RemoveItemCommand { get; }
        public ICommand LoadOrdersCommand { get; }
        public ICommand CancelOrderCommand { get; }

        public ICommand AddDishCommand { get; }
        public ICommand AddMenuCommand { get; }

        public OrderViewModel()
        {
            var ctx = new RestaurantContext();
            _bll = new OrderBLL(new OrderDAL(ctx), new DishDAL(ctx), new MenuDAL(ctx));

            PlaceOrderCommand = new RelayCommand(
                async _ => await PlaceAsync(),
                _ => Cart.Count > 0 && SessionManager.IsClient);

            RemoveItemCommand = new RelayCommand(item =>
            {
                if (item is CartItemViewModel ci)
                {
                    Cart.Remove(ci);
                    OnPropertyChanged(nameof(CartTotal));
                }
            });

            LoadOrdersCommand = new RelayCommand(async _ => await LoadMyOrdersAsync());
            CancelOrderCommand = new RelayCommand(async o =>
            {
                if (o is Order order) await CancelAsync(order);
            });

            AddDishCommand = new RelayCommand(param =>
            {
                if (param is Dish dish)
                {
                    var cartItem = new CartItemViewModel
                    {
                        DishId = dish.Id,
                        MenuId = null,
                        Name = dish.Name,
                        UnitPrice = dish.Price,
                        Qty = 1
                    };
                    AddToCart(cartItem);
                }
            });

            AddMenuCommand = new RelayCommand(param =>
            {
                if (param is Menu menu)
                {
                    decimal menuPrice = menu.Dishes != null ? menu.Dishes.Sum(d => d.Price) : 0;

                    var cartItem = new CartItemViewModel
                    {
                        DishId = null,
                        MenuId = menu.Id,
                        Name = menu.Name,
                        UnitPrice = menuPrice,
                        Qty = 1
                    };
                    AddToCart(cartItem);
                }
            });
        }

        public void AddToCart(CartItemViewModel item)
        {
            var existing = Cart.FirstOrDefault(c =>
                c.DishId == item.DishId && c.MenuId == item.MenuId);
            if (existing != null)
            {
                existing.Qty++;
                OnPropertyChanged(nameof(Cart));
            }
            else
            {
                Cart.Add(item);
            }
            OnPropertyChanged(nameof(CartTotal));
        }

        private async Task PlaceAsync()
        {
            if (!SessionManager.IsClient)
            {
                MessageBox.Show("Autentificati-va ca si client.", "Acces restrictionat");
                return;
            }

            IsBusy = true;
            var items = Cart.Select(c => (c.DishId, c.MenuId, c.Qty, c.UnitPrice)).ToList();

            bool success = await _bll.PlaceOrderAsync(SessionManager.CurrentUser!.Id, items);

            if (success)
            {
                Cart.Clear();
                OnPropertyChanged(nameof(CartTotal));
                Status = "Comanda plasata cu succes!";
                MessageBox.Show("Comanda inregistrata!", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                Status = "Comanda a esuat din cauza stocului.";
            }

            IsBusy = false;
        }

        public async Task LoadMyOrdersAsync()
        {
            if (!SessionManager.IsLoggedIn) return;
            IsBusy = true;
            var orders = await _bll.GetMyOrdersAsync(SessionManager.CurrentUser!.Id);
            MyOrders = new ObservableCollection<Order>(orders);
            IsBusy = false;
        }

        private async Task CancelAsync(Order o)
        {
            if (!o.IsActive)
            {
                MessageBox.Show("Comanda nu mai poate fi anulata.");
                return;
            }
            await _bll.CancelAsync(o.Id);
            await LoadMyOrdersAsync();
        }
    }
}