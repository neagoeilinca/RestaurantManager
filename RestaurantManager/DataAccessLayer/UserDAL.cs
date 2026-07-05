using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RestaurantManager.Models;

namespace RestaurantManager.DataAccessLayer
{
    public class UserDAL
    {
        private readonly RestaurantContext _ctx;
        public UserDAL(RestaurantContext ctx) => _ctx = ctx;

        public async Task<User?> LoginAsync(string email, string password)
        {
            var p1 = new SqlParameter("@Email", email);
            var p2 = new SqlParameter("@Password", password);
            var list = await _ctx.Users
                .FromSqlRaw("EXEC GetUserByEmailAndPassword @Email, @Password", p1, p2)
                .ToListAsync();
            return list.Count > 0 ? list[0] : null;
        }

        public async Task RegisterAsync(string firstName, string lastName,
            string email, string phone, string address, string password)
        {
            var p1 = new SqlParameter("@FirstName", firstName);
            var p2 = new SqlParameter("@LastName", lastName);
            var p3 = new SqlParameter("@Email", email);
            var p4 = new SqlParameter("@Phone", phone);
            var p5 = new SqlParameter("@Address", address);
            var p6 = new SqlParameter("@Password", password);
            await _ctx.Database.ExecuteSqlRawAsync(
                "EXEC InsertUser @FirstName, @LastName, @Email, @Phone, @Address, @Password",
                p1, p2, p3, p4, p5, p6);
        }
    }
}
