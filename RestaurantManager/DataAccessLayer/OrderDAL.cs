using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Threading.Tasks;
using RestaurantManager.Models;

namespace RestaurantManager.DataAccessLayer
{
    public class OrderDAL
    {
        private readonly RestaurantContext _ctx;
        public OrderDAL(RestaurantContext ctx) => _ctx = ctx;

        public async Task<List<Order>> GetByUserIdAsync(int userId)
        {
            var p = new SqlParameter("@UserId", userId);

            var rawOrders = await _ctx.Orders
                .FromSqlRaw("EXEC GetOrdersByUserId @UserId", p)
                .ToListAsync();

            var ids = rawOrders.Select(o => o.Id).ToList();

            return await _ctx.Orders
                .Where(o => ids.Contains(o.Id))
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Dish)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Menu)
                .OrderByDescending(o => o.OrderDate)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Order>> GetAllAsync()
        {
            var rawOrders = await _ctx.Orders
                .FromSqlRaw("EXEC GetAllOrders")
                .ToListAsync();

            var ids = rawOrders.Select(o => o.Id).ToList();

            return await _ctx.Orders
                .Where(o => ids.Contains(o.Id))
                .Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Dish)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Menu)
                .OrderByDescending(o => o.OrderDate)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Order>> GetActiveAsync()
        {
            var rawOrders = await _ctx.Orders
                .FromSqlRaw("EXEC GetActiveOrders")
                .ToListAsync();

            var ids = rawOrders.Select(o => o.Id).ToList();

            return await _ctx.Orders
                .Where(o => ids.Contains(o.Id))
                .Include(o => o.User)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Dish)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Menu)
                .OrderByDescending(o => o.OrderDate)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> InsertAsync(string orderCode, int userId, decimal totalCost,
            decimal? transportFee, decimal? discountApplied, DateTime estimatedDelivery)
        {
            var p1 = new SqlParameter("@OrderCode", orderCode);
            var p2 = new SqlParameter("@UserId", userId);
            var p3 = new SqlParameter("@TotalCost", totalCost);
            var p4 = new SqlParameter("@TransportFee", (object?)transportFee ?? DBNull.Value);
            var p5 = new SqlParameter("@DiscountApplied", (object?)discountApplied ?? DBNull.Value);
            var p6 = new SqlParameter("@EstimatedDelivery", estimatedDelivery);
            var pOut = new SqlParameter("@NewId", SqlDbType.Int) { Direction = ParameterDirection.Output };

            await _ctx.Database.ExecuteSqlRawAsync(
                "EXEC InsertOrder @OrderCode, @UserId, @TotalCost, @TransportFee," +
                " @DiscountApplied, @EstimatedDelivery, @NewId OUTPUT",
                p1, p2, p3, p4, p5, p6, pOut);

            if (pOut.Value == null || pOut.Value == DBNull.Value)
            {
                throw new InvalidOperationException("Eroare: Procedura InsertOrder nu a returnat un ID.");
            }

            return (int)pOut.Value;
        }

        public async Task InsertItemAsync(int orderId, int? dishId, int? menuId, int quantity)
        {
            var p1 = new SqlParameter("@OrderId", orderId);
            var p2 = new SqlParameter("@DishId", (object?)dishId ?? DBNull.Value);
            var p3 = new SqlParameter("@MenuId", (object?)menuId ?? DBNull.Value);
            var p4 = new SqlParameter("@Quantity", quantity);
            await _ctx.Database.ExecuteSqlRawAsync(
                "EXEC InsertOrderItem @OrderId, @DishId, @MenuId, @Quantity",
                p1, p2, p3, p4);
        }

        public async Task UpdateStatusAsync(int orderId, string status)
        {
            var p1 = new SqlParameter("@OrderId", orderId);
            var p2 = new SqlParameter("@Status", status);
            await _ctx.Database.ExecuteSqlRawAsync(
                "EXEC UpdateOrderStatus @OrderId, @Status", p1, p2);
        }

        public async Task DecrementStockAsync(int dishId, decimal quantity)
        {
            var p1 = new SqlParameter("@DishId", dishId);
            var p2 = new SqlParameter("@Quantity", quantity);
            await _ctx.Database.ExecuteSqlRawAsync(
                "EXEC DecrementDishStock @DishId, @Quantity", p1, p2);
        }

        public async Task<int> CountRecentAsync(int userId, int days)
        {
            var p1 = new SqlParameter("@UserId", userId);
            var p2 = new SqlParameter("@Days", days);
            var pOut = new SqlParameter("@Count", SqlDbType.Int) { Direction = ParameterDirection.Output };

            await _ctx.Database.ExecuteSqlRawAsync(
                "EXEC CountRecentOrders @UserId, @Days, @Count OUTPUT", p1, p2, pOut);

            if (pOut.Value == null || pOut.Value == DBNull.Value) return 0;
            return (int)pOut.Value;
        }
    }
}