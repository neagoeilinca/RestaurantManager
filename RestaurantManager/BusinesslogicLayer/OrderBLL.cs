using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows; 
using RestaurantManager.DataAccessLayer;
using RestaurantManager.Helpers;
using RestaurantManager.Models;

namespace RestaurantManager.BusinesslogicLayer
{
    public class OrderBLL
    {
        private readonly OrderDAL _dal;
        private readonly DishDAL _dishDal;
        private readonly MenuDAL _menuDal;

        public OrderBLL(OrderDAL dal, DishDAL dishDal, MenuDAL menuDal)
        {
            _dal = dal;
            _dishDal = dishDal;
            _menuDal = menuDal;
        }

        public Task<List<Order>> GetMyOrdersAsync(int userId) => _dal.GetByUserIdAsync(userId);
        public Task<List<Order>> GetAllAsync() => _dal.GetAllAsync();
        public Task<List<Order>> GetActiveAsync() => _dal.GetActiveAsync();
        public Task UpdateStatusAsync(int id, string status) => _dal.UpdateStatusAsync(id, status);
        public Task CancelAsync(int id) => _dal.UpdateStatusAsync(id, "anulata");

        public async Task<bool> PlaceOrderAsync(
    int userId,
    List<(int? DishId, int? MenuId, int Qty, decimal UnitPrice)> items)
        {
            try
            {
                foreach (var item in items)
                {
                    if (item.DishId.HasValue)
                    {
                        var dish = await _dishDal.GetByIdAsync(item.DishId.Value);
                        if (dish != null)
                        {
                            decimal portionSize = GetNumericQuantity(dish.PortionQuantity);
                            decimal totalNeeded = portionSize * item.Qty;
                            if (dish.TotalQuantity < totalNeeded)
                            {
                                throw new Exception($"Stoc insuficient pentru '{dish.Name}'.\nDisponibil: {dish.TotalQuantity} {dish.QuantityUnit}.\nNecesar: {totalNeeded} {dish.QuantityUnit}.");
                            }
                        }
                    }
                    if (item.MenuId.HasValue)
                    {
                        var menu = await _menuDal.GetByIdAsync(item.MenuId.Value);
                        if (menu != null)
                        {
                            foreach (var d in menu.Dishes)
                            {
                                decimal portionSize = GetNumericQuantity(d.PortionQuantity);
                                decimal totalNeeded = portionSize * item.Qty;
                                if (d.TotalQuantity < totalNeeded)
                                {
                                    throw new Exception($"Stoc insuficient pentru '{d.Name}' din meniul '{menu.Name}'.\nDisponibil: {d.TotalQuantity} {d.QuantityUnit}.");
                                }
                            }
                        }
                    }
                }

                decimal basePrice = items.Sum(i => i.UnitPrice * i.Qty);
                decimal discount = 0;
                if (basePrice > AppConfig.OrderDiscountThreshold)
                    discount = Math.Round(basePrice * AppConfig.OrderDiscountPercent / 100, 2);

                decimal afterDiscount = basePrice - discount;
                decimal transport = afterDiscount < AppConfig.FreeDeliveryThreshold ? AppConfig.DeliveryFee : 0;
                decimal total = afterDiscount + transport;

                string code = $"ORD-{DateTime.Now:yyyyMMddHHmmss}-{userId}";
                DateTime eta = DateTime.Now.AddMinutes(45);

                int orderId = await _dal.InsertAsync(code, userId, total,
                    transport > 0 ? transport : (decimal?)null,
                    discount > 0 ? discount : (decimal?)null, eta);

                foreach (var item in items)
                    await _dal.InsertItemAsync(orderId, item.DishId, item.MenuId, item.Qty);

                return true; 
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Informație Stoc", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false; 
            }
        }

        private decimal GetNumericQuantity(string portionQty)
        {
            if (string.IsNullOrEmpty(portionQty)) return 0;

            string clean = new string(portionQty.Where(c => char.IsDigit(c) || c == '.' || c == ',').ToArray());

            decimal.TryParse(clean.Replace(',', '.'), out decimal result);
            return result;
        }

        public async Task FinalizeDeliveryAsync(Order order)
        {
            foreach (var oi in order.OrderItems)
            {
                if (oi.DishId.HasValue && oi.Dish != null)
                {
                    decimal portionDecimal = GetNumericQuantity(oi.Dish.PortionQuantity);
                    decimal consumed = portionDecimal * oi.Quantity;
                    await _dal.DecrementStockAsync(oi.DishId.Value, consumed);
                }

                if (oi.MenuId.HasValue && oi.Menu != null)
                {
                    foreach (var dish in oi.Menu.Dishes)
                    {
                        decimal portionDecimal = GetNumericQuantity(dish.PortionQuantity);
                        decimal consumed = portionDecimal * oi.Quantity;
                        await _dal.DecrementStockAsync(dish.Id, consumed);
                    }
                }
            }
        }
    }
}