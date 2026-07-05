using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq; 
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using RestaurantManager.BusinesslogicLayer;
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Helpers;
using RestaurantManager.Models;

namespace RestaurantManager.ViewModels
{
    public class DishManagementViewModel : BaseViewModel
    {
        private readonly DishBLL _dishBll;
        private readonly CategoryBLL _catBll;

        private ObservableCollection<Dish> _dishes = new();
        private ObservableCollection<Category> _categories = new();
        private Dish? _selected;
        private string _fName = string.Empty;
        private decimal _fPrice;
        private decimal _fPortion;
        private string _fUnit = "g";
        private decimal _fTotal;
        private Category? _fCategory;
        private string _message = string.Empty;
        private bool _isBusy;

        public ObservableCollection<Dish> Dishes { get => _dishes; set => SetProperty(ref _dishes, value); }
        public ObservableCollection<Category> Categories { get => _categories; set => SetProperty(ref _categories, value); }

        public Dish? Selected
        {
            get => _selected;
            set { SetProperty(ref _selected, value); if (value != null) PopulateForm(value); }
        }

        public string FormName { get => _fName; set => SetProperty(ref _fName, value); }
        public decimal FormPrice { get => _fPrice; set => SetProperty(ref _fPrice, value); }
        public decimal FormPortion { get => _fPortion; set => SetProperty(ref _fPortion, value); }
        public string FormUnit { get => _fUnit; set => SetProperty(ref _fUnit, value); }
        public decimal FormTotal { get => _fTotal; set => SetProperty(ref _fTotal, value); }
        public Category? FormCategory { get => _fCategory; set => SetProperty(ref _fCategory, value); }
        public string Message { get => _message; set => SetProperty(ref _message, value); }
        public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }

        public List<string> Units { get; } = new() { "g", "ml", "buc" };

        public ICommand LoadCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        public DishManagementViewModel()
        {
            var ctx = new RestaurantContext();
            _dishBll = new DishBLL(new DishDAL(ctx));
            _catBll = new CategoryBLL(new CategoryDAL(ctx));

            LoadCommand = new RelayCommand(async _ => await LoadAsync());
            AddCommand = new RelayCommand(async _ => await AddAsync());
            UpdateCommand = new RelayCommand(async _ => await UpdateAsync(), _ => Selected != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => Selected != null);
            ClearCommand = new RelayCommand(_ => ClearForm());
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            Dishes = new ObservableCollection<Dish>(await _dishBll.GetAllAsync());
            Categories = new ObservableCollection<Category>(await _catBll.GetAllAsync());
            IsBusy = false;
        }

        private void PopulateForm(Dish d)
        {
            FormName = d.Name;
            FormPrice = d.Price;

            if (!string.IsNullOrEmpty(d.PortionQuantity))
            {
                string cleanQty = new string(d.PortionQuantity.Where(c => char.IsDigit(c) || c == '.' || c == ',').ToArray());
                decimal.TryParse(cleanQty, out decimal portionDecimal);
                FormPortion = portionDecimal;
            }
            else
            {
                FormPortion = 0;
            }

            FormUnit = d.QuantityUnit;
            FormTotal = d.TotalQuantity;
            FormCategory = d.Category;
        }

        private void ClearForm()
        {
            Selected = null;
            FormName = string.Empty;
            FormPrice = 0;
            FormPortion = 0;
            FormUnit = "g";
            FormTotal = 0;
            FormCategory = null;
            Message = string.Empty;
        }

        private async Task AddAsync()
        {
            if (FormCategory == null) { Message = "Selectati o categorie."; return; }
            IsBusy = true;
            var (ok, msg) = await _dishBll.AddAsync(
                FormName, FormPrice, FormPortion, FormUnit, FormTotal, FormCategory.Id);
            Message = msg;
            if (ok) { ClearForm(); await LoadAsync(); }
            IsBusy = false;
        }

        private async Task UpdateAsync()
        {
            if (Selected == null || FormCategory == null) return;
            IsBusy = true;
            var (ok, msg) = await _dishBll.UpdateAsync(
                Selected.Id, FormName, FormPrice, FormPortion, FormUnit, FormTotal, FormCategory.Id);
            Message = msg;
            if (ok) { ClearForm(); await LoadAsync(); }
            IsBusy = false;
        }

        private async Task DeleteAsync()
        {
            if (Selected == null) return;
            IsBusy = true;
            await _dishBll.DeleteAsync(Selected.Id);
            Message = "Preparat sters.";
            ClearForm();
            await LoadAsync();
            IsBusy = false;
        }
    }
}