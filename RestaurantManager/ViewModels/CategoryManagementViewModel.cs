using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Input;
using RestaurantManager.BusinesslogicLayer;
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Helpers;
using RestaurantManager.Models;

namespace RestaurantManager.ViewModels
{
    public class CategoryManagementViewModel : BaseViewModel
    {
        private readonly CategoryBLL _bll;

        private ObservableCollection<Category> _cats = new();
        private Category? _selected;
        private string _formName = string.Empty;
        private string _message = string.Empty;
        private bool _isBusy;

        public ObservableCollection<Category> Categories
        {
            get => _cats;
            set => SetProperty(ref _cats, value);
        }
        public Category? Selected
        {
            get => _selected;
            set { SetProperty(ref _selected, value); FormName = value?.Name ?? string.Empty; }
        }
        public string FormName { get => _formName; set => SetProperty(ref _formName, value); }
        public string Message { get => _message; set => SetProperty(ref _message, value); }
        public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }

        public ICommand LoadCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }

        public CategoryManagementViewModel()
        {
            var ctx = new RestaurantContext();
            _bll = new CategoryBLL(new CategoryDAL(ctx));

            LoadCommand = new RelayCommand(async _ => await LoadAsync());
            AddCommand = new RelayCommand(async _ => await AddAsync());
            UpdateCommand = new RelayCommand(async _ => await UpdateAsync(), _ => Selected != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => Selected != null);
        }

        public async Task LoadAsync()
        {
            IsBusy = true;
            Categories = new ObservableCollection<Category>(await _bll.GetAllAsync());
            IsBusy = false;
        }

        private async Task AddAsync()
        {
            IsBusy = true;
            var (ok, msg) = await _bll.AddAsync(FormName);
            Message = msg;
            if (ok) { FormName = string.Empty; await LoadAsync(); }
            IsBusy = false;
        }

        private async Task UpdateAsync()
        {
            if (Selected == null) return;
            IsBusy = true;
            var (ok, msg) = await _bll.UpdateAsync(Selected.Id, FormName);
            Message = msg;
            if (ok) await LoadAsync();
            IsBusy = false;
        }

        private async Task DeleteAsync()
        {
            if (Selected == null) return;

            IsBusy = true;
            Message = string.Empty; 

            try
            {
                await _bll.DeleteAsync(Selected.Id);

                Message = "Categorie ștearsă cu succes.";
                Selected = null;
                await LoadAsync();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("REFERENCE") || ex.Message.Contains("preparate"))
                {
                    Message = "Eroare: Ștergeți mai întâi preparatele din această categorie!";
                }
                else
                {
                    Message = "Eroare la ștergere: " + ex.Message;
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
