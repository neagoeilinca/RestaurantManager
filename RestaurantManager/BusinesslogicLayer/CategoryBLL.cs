using System;
using System.Collections.Generic;
using System.Text;
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Models;

namespace RestaurantManager.BusinesslogicLayer
{
    public class CategoryBLL
    {
        private readonly CategoryDAL _dal;
        public CategoryBLL(CategoryDAL dal) => _dal = dal;

        public Task<List<Category>> GetAllAsync() => _dal.GetAllAsync();

        public async Task<(bool Ok, string Message)> AddAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Numele categoriei este obligatoriu.");
            await _dal.InsertAsync(name.Trim());
            return (true, "Categorie adaugata cu succes.");
        }

        public async Task<(bool Ok, string Message)> UpdateAsync(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Numele categoriei este obligatoriu.");
            await _dal.UpdateAsync(id, name.Trim());
            return (true, "Categorie actualizata cu succes.");
        }

        public Task DeleteAsync(int id) => _dal.DeleteAsync(id);
    }
}
