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
    public class MenuViewModel : BaseViewModel
    {
        private readonly MenuBLL _bll;

        private ObservableCollection<Dish> _dishes = new();
        private ObservableCollection<Menu> _menus = new();
        private string _keyword = string.Empty;
        private string _searchType = "Denumire";
        private bool _contains = true;
        private bool _isBusy;
        private string _status = string.Empty;

        public ObservableCollection<Dish> Dishes { get => _dishes; set => SetProperty(ref _dishes, value); }
        public ObservableCollection<Menu> Menus { get => _menus; set => SetProperty(ref _menus, value); }

        public string Keyword { get => _keyword; set => SetProperty(ref _keyword, value); }
        public string SearchType { get => _searchType; set => SetProperty(ref _searchType, value); }
        public bool Contains { get => _contains; set => SetProperty(ref _contains, value); }
        public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }
        public string Status { get => _status; set => SetProperty(ref _status, value); }

        public List<string> SearchTypes { get; } = new() { "Denumire", "Alergen" };

        public ICommand LoadCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand ResetCommand { get; }

        public MenuViewModel()
        {
            var ctx = new RestaurantContext();
            _bll = new MenuBLL(new DishDAL(ctx), new MenuDAL(ctx));

            LoadCommand = new RelayCommand(async _ => await LoadAllAsync());
            SearchCommand = new RelayCommand(async _ => await SearchAsync());
            ResetCommand = new RelayCommand(async _ => { Keyword = string.Empty; await LoadAllAsync(); });

            _ = LoadAllAsync();
        }

        public async Task LoadAllAsync()
        {
            IsBusy = true;
            var dishes = await _bll.GetAllDishesAsync();
            var menus = await _bll.GetAllMenusAsync();
            Dishes = new ObservableCollection<Dish>(dishes);
            Menus = new ObservableCollection<Menu>(menus);
            Status = $"{dishes.Count} preparate, {menus.Count} meniuri.";
            IsBusy = false;
        }

        private async Task SearchAsync()
        {
            if (string.IsNullOrWhiteSpace(Keyword))
            {
                await LoadAllAsync();
                return;
            }

            IsBusy = true;
            (List<Dish> dishes, List<Menu> menus) result;

            if (SearchType == "Alergen")
                result = await _bll.SearchByAllergenAsync(Keyword, Contains);
            else
                result = await _bll.SearchByNameAsync(Keyword);

            Dishes = new ObservableCollection<Dish>(result.dishes);
            Menus = new ObservableCollection<Menu>(result.menus);
            Status = $"Rezultate: {result.dishes.Count} preparate, {result.menus.Count} meniuri.";
            IsBusy = false;
        }
    }
}