using System;
using System.Collections.Generic;
using System.Text;
using RestaurantManager.Models;

namespace RestaurantManager.Helpers
{
    public static class SessionManager
    {
        public static User? CurrentUser { get; private set; }

        public static bool IsLoggedIn => CurrentUser != null;
        public static bool IsClient => CurrentUser?.Role == "client";
        public static bool IsEmployee => CurrentUser?.Role == "angajat";

        public static void Login(User user) => CurrentUser = user;
        public static void Logout() => CurrentUser = null;
    }
}
