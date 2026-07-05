using System;
using System.Collections.Generic;
using System.Text;
using RestaurantManager.Models;

namespace RestaurantManager.ViewModels
{
    public class CartItemViewModel : BaseViewModel
    {
        private int _qty;

        public int? DishId { get; set; }
        public int? MenuId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }

        public int Qty
        {
            get => _qty;
            set
            {
                if (value < 1) value = 1;
                SetProperty(ref _qty, value);
                OnPropertyChanged(nameof(Total));
            }
        }

        public decimal Total => UnitPrice * Qty;

        public static CartItemViewModel FromDish(Dish d) => new()
        {
            DishId = d.Id,
            Name = d.Name,
            UnitPrice = d.Price,
            Qty = 1
        };

        public static CartItemViewModel FromMenu(Menu m, decimal discountPct) => new()
        {
            MenuId = m.Id,
            Name = $"Meniu: {m.Name}",
            UnitPrice = m.GetPrice(discountPct),
            Qty = 1
        };
    }
}
