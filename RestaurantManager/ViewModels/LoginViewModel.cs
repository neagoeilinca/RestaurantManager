using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using RestaurantManager.BusinesslogicLayer;
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Helpers;
using RestaurantManager.Models;
using RestaurantManager.Views;

namespace RestaurantManager.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly UserBLL _bll;

        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _error = string.Empty;
        private bool _isBusy;

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }
        public string Error
        {
            get => _error;
            set => SetProperty(ref _error, value);
        }
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand GoToRegisterCommand { get; }
        public ICommand GuestCommand { get; }

        public LoginViewModel()
        {
            var ctx = new RestaurantContext();
            _bll = new UserBLL(new UserDAL(ctx));

            LoginCommand = new RelayCommand(async _ => await DoLoginAsync());
            GoToRegisterCommand = new RelayCommand(_ => OpenRegister());
            GuestCommand = new RelayCommand(_ => OpenMain());
        }

        private async Task DoLoginAsync()
        {
            Error = string.Empty;
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                Error = "Introduceti email si parola.";
                return;
            }
            IsBusy = true;
            var user = await _bll.LoginAsync(Email, Password);
            IsBusy = false;

            if (user == null)
            {
                Error = "Email sau parola incorecte.";
                return;
            }
            OpenMain();
        }

        private void OpenMain()
        {
            var main = new MainWindow();
            main.Show();
            foreach (Window w in Application.Current.Windows)
                if (w is LoginWindow) { w.Close(); break; }
        }

        private void OpenRegister()
        {
            new RegisterWindow().ShowDialog();
        }
    }

}
