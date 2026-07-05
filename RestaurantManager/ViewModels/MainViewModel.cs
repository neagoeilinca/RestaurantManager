using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;
using RestaurantManager.Helpers;
using RestaurantManager.Views;

namespace RestaurantManager.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        public MenuViewModel MenuVM { get; } = new();
        public OrderViewModel OrderVM { get; } = new();
        public EmployeeViewModel EmpVM { get; } = new();
        public DishManagementViewModel DishMgmtVM { get; } = new();
        public CategoryManagementViewModel CatMgmtVM { get; } = new();

        public bool IsLoggedIn => SessionManager.CurrentUser != null;
        public bool IsClient => SessionManager.CurrentUser?.Role?.ToLower() == "client";
        public bool IsEmployee => SessionManager.CurrentUser?.Role?.ToLower() == "angajat";

        public string WelcomeMessage => IsLoggedIn
            ? $"Conectat ca: {SessionManager.CurrentUser.FirstName} ({SessionManager.CurrentUser.Role})"
            : "Mod vizitator";

        public ICommand LoginNavigationCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel()
        {
            LoginNavigationCommand = new RelayCommand(windowParam =>
            {
                if (windowParam is Window currentWindow)
                {
                    new LoginWindow().Show();
                    currentWindow.Close();
                }
            });

            LogoutCommand = new RelayCommand(windowParam =>
            {
                SessionManager.Logout();
                if (windowParam is Window currentWindow)
                {
                    new MainWindow().Show(); 
                    currentWindow.Close();
                }
            });
        }
    }
}