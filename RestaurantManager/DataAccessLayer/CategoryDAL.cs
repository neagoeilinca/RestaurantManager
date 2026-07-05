using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using RestaurantManager.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace RestaurantManager.DataAccessLayer
{
    public class CategoryDAL
    {
        private readonly RestaurantContext _ctx;
        public CategoryDAL(RestaurantContext ctx) => _ctx = ctx;

        public async Task<List<Category>> GetAllAsync()
    => await _ctx.Categories
        .FromSqlRaw("EXEC GetAllCategories")
        .AsNoTracking() 
        .ToListAsync();

        public async Task InsertAsync(string name)
        {
            var p = new SqlParameter("@Name", name);
            await _ctx.Database.ExecuteSqlRawAsync("EXEC InsertCategory @Name", p);
        }

        public async Task UpdateAsync(int id, string name)
        {
            var p1 = new SqlParameter("@Id", id);
            var p2 = new SqlParameter("@Name", name);
            await _ctx.Database.ExecuteSqlRawAsync("EXEC UpdateCategory @Id, @Name", p1, p2);
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var p = new SqlParameter("@Id", id);
                await _ctx.Database.ExecuteSqlRawAsync("EXEC DeleteCategory @Id", p);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    throw new Exception("Nu puteți șterge această categorie deoarece conține preparate. Ștergeți întâi preparatele din ea!");
                }
                throw;
            }
        }
    }
}
