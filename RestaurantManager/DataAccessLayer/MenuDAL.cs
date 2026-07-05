using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RestaurantManager.Models;

namespace RestaurantManager.DataAccessLayer
{
    public class MenuDAL
    {
        private readonly RestaurantContext _ctx;
        public MenuDAL(RestaurantContext ctx) => _ctx = ctx;

        public async Task<List<Menu>> GetAllAsync()
            => await _ctx.Menus
                .Include(m => m.Category)
                .Include(m => m.Dishes)                     
                    .ThenInclude(d => d.Allergens)          
                .Include(m => m.Dishes)                     
                    .ThenInclude(d => d.DishImages)         
                .AsNoTracking()
                .ToListAsync();

        public async Task<Menu?> GetByIdAsync(int id)
        {
            return await _ctx.Menus
                .Include(m => m.Dishes)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task InsertAsync(string name, int categoryId)
        {
            var p1 = new SqlParameter("@Name", name);
            var p2 = new SqlParameter("@CategoryId", categoryId);
            await _ctx.Database.ExecuteSqlRawAsync("EXEC InsertMenu @Name, @CategoryId", p1, p2);
        }

        public async Task UpdateAsync(int id, string name, int categoryId)
        {
            var p1 = new SqlParameter("@Id", id);
            var p2 = new SqlParameter("@Name", name);
            var p3 = new SqlParameter("@CategoryId", categoryId);
            await _ctx.Database.ExecuteSqlRawAsync("EXEC UpdateMenu @Id, @Name, @CategoryId", p1, p2, p3);
        }

        public async Task DeleteAsync(int id)
        {
            var p = new SqlParameter("@Id", id);
            await _ctx.Database.ExecuteSqlRawAsync("EXEC DeleteMenu @Id", p);
        }
    }
}