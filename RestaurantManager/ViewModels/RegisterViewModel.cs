using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using RestaurantManager.BusinesslogicLayer;
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Helpers;
using RestaurantManager.Models;

namespace RestaurantManager.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly UserBLL _bll;

        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;
        private string _phone = string.Empty;
        private string _address = string.Empty;
        private string _password = string.Empty;
        private string _message = string.Empty;
        private bool _isBusy;

        public string FirstName { get => _firstName; set => SetProperty(ref _firstName, value); }
        public string LastName { get => _lastName; set => SetProperty(ref _lastName, value); }
        public string Email { get => _email; set => SetProperty(ref _email, value); }
        public string Phone { get => _phone; set => SetProperty(ref _phone, value); }
        public string Address { get => _address; set => SetProperty(ref _address, value); }
        public string Password { get => _password; set => SetProperty(ref _password, value); }
        public string Message { get => _message; set => SetProperty(ref _message, value); }
        public bool IsBusy { get => _isBusy; set => SetProperty(ref _isBusy, value); }

        public ICommand RegisterCommand { get; }

        public RegisterViewModel()
        {
            var ctx = new RestaurantContext();
            _bll = new UserBLL(new UserDAL(ctx));
            RegisterCommand = new RelayCommand(async _ => await DoRegisterAsync());
        }

        private async Task DoRegisterAsync()
        {
            IsBusy = true;
            var (ok, msg) = await _bll.RegisterAsync(
                FirstName, LastName, Email, Phone, Address, Password);
            IsBusy = false;
            Message = msg;

            if (ok)
                MessageBox.Show("Cont creat! Va puteti autentifica acum.",
                    "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
