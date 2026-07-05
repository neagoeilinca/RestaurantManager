using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RestaurantManager.Models;

namespace RestaurantManager.DataAccessLayer
{
    public class DishDAL
    {
        private readonly RestaurantContext _ctx;
        public DishDAL(RestaurantContext ctx) => _ctx = ctx;

        public async Task<List<Dish>> GetAllAsync()
            => await _ctx.Dishes
                .Include(d => d.Category)
                .Include(d => d.DishImages)
                .Include(d => d.Allergens)
                .AsNoTracking() 
                .ToListAsync();

        public async Task<Dish?> GetByIdAsync(int id)
        {
            return await _ctx.Dishes
                .Include(d => d.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<Dish>> GetLowStockAsync(decimal threshold)
        {
            var p = new SqlParameter("@Threshold", threshold);

            var rawResults = await _ctx.Dishes
                .FromSqlRaw("EXEC GetLowStockDishes @Threshold", p)
                .ToListAsync();

            var ids = rawResults.Select(d => d.Id).ToList();

            return await _ctx.Dishes
                .Where(d => ids.Contains(d.Id))
                .OrderBy(d => d.TotalQuantity)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task InsertAsync(string name, decimal price, decimal portionQty,
            string unit, decimal totalQty, int categoryId)
        {
            var p1 = new SqlParameter("@Name", name);
            var p2 = new SqlParameter("@Price", price);
            var p3 = new SqlParameter("@PortionQuantity", portionQty);
            var p4 = new SqlParameter("@QuantityUnit", unit);
            var p5 = new SqlParameter("@TotalQuantity", totalQty);
            var p6 = new SqlParameter("@CategoryId", categoryId);

            await _ctx.Database.ExecuteSqlRawAsync(
                "EXEC InsertDish @Name, @Price, @PortionQuantity, @QuantityUnit, @TotalQuantity, @CategoryId",
                p1, p2, p3, p4, p5, p6);
        }

        public async Task UpdateAsync(int id, string name, decimal price, decimal portionQty,
            string unit, decimal totalQty, int categoryId)
        {
            var p1 = new SqlParameter("@Id", id);
            var p2 = new SqlParameter("@Name", name);
            var p3 = new SqlParameter("@Price", price);
            var p4 = new SqlParameter("@PortionQuantity", portionQty);
            var p5 = new SqlParameter("@QuantityUnit", unit);
            var p6 = new SqlParameter("@TotalQuantity", totalQty);
            var p7 = new SqlParameter("@CategoryId", categoryId);

            await _ctx.Database.ExecuteSqlRawAsync(
                "EXEC UpdateDish @Id, @Name, @Price, @PortionQuantity, @QuantityUnit, @TotalQuantity, @CategoryId",
                p1, p2, p3, p4, p5, p6, p7);
        }

        public async Task DeleteAsync(int id)
        {
            var p = new SqlParameter("@Id", id);
            await _ctx.Database.ExecuteSqlRawAsync("EXEC DeleteDish @Id", p);
        }
    }
}