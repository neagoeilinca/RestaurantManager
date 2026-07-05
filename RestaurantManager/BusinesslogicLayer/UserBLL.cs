using System;
using System.Collections.Generic;
using System.Text;
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Helpers;
using RestaurantManager.Models;

namespace RestaurantManager.BusinesslogicLayer
{
    public class UserBLL
    {
        private readonly UserDAL _dal;
        public UserBLL(UserDAL dal) => _dal = dal;

        public async Task<User?> LoginAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;
            var user = await _dal.LoginAsync(email.Trim(), password);
            if (user != null) SessionManager.Login(user);
            return user;
        }

        public void Logout() => SessionManager.Logout();

        public async Task<(bool Ok, string Message)> RegisterAsync(
            string firstName, string lastName,
            string email, string phone, string address, string password)
        {
            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                return (false, "Numele si prenumele sunt obligatorii.");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                return (false, "Adresa de email este invalida.");
            if (string.IsNullOrWhiteSpace(phone))
                return (false, "Numarul de telefon este obligatoriu.");
            if (string.IsNullOrWhiteSpace(address))
                return (false, "Adresa de livrare este obligatorie.");
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                return (false, "Parola trebuie sa aiba minim 6 caractere.");

            await _dal.RegisterAsync(
                firstName.Trim(), lastName.Trim(),
                email.Trim(), phone.Trim(), address.Trim(), password);
            return (true, "Cont creat cu succes!");
        }
    }
}
