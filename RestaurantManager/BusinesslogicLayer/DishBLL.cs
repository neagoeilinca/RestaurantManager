using System;
using System.Collections.Generic;
using System.Text;
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Helpers;
using RestaurantManager.Models;

namespace RestaurantManager.BusinesslogicLayer
{
    public class DishBLL
    {
        private readonly DishDAL _dal;
        public DishBLL(DishDAL dal) => _dal = dal;

        public Task<List<Dish>> GetAllAsync() => _dal.GetAllAsync();

        public Task<List<Dish>> GetLowStockAsync()
            => _dal.GetLowStockAsync(AppConfig.LowStockThreshold);

        public async Task<(bool Ok, string Message)> AddAsync(
            string name, decimal price, decimal portionQty,
            string unit, decimal totalQty, int categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Denumirea este obligatorie.");
            if (price <= 0)
                return (false, "Pretul trebuie sa fie mai mare decat 0.");
            if (portionQty <= 0)
                return (false, "Cantitatea/portie trebuie sa fie mai mare decat 0.");

            await _dal.InsertAsync(name.Trim(), price, portionQty, unit, totalQty, categoryId);
            return (true, "Preparat adaugat cu succes.");
        }

        public async Task<(bool Ok, string Message)> UpdateAsync(
            int id, string name, decimal price, decimal portionQty,
            string unit, decimal totalQty, int categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Denumirea este obligatorie.");
            if (price <= 0)
                return (false, "Pretul trebuie sa fie mai mare decat 0.");

            await _dal.UpdateAsync(id, name.Trim(), price, portionQty, unit, totalQty, categoryId);
            return (true, "Preparat actualizat cu succes.");
        }

        public Task DeleteAsync(int id) => _dal.DeleteAsync(id);
    }

}
