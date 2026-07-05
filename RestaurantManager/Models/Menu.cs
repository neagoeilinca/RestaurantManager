using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManager.Models;

public partial class Menu
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int CategoryId { get; set; }

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Dish> Dishes { get; set; } = new List<Dish>();

    public decimal TotalPrice => Dishes?.Sum(d => d.Price) ?? 0;
    public decimal GetPrice(decimal discountPercent)
    {
        decimal total = Dishes.Sum(d => d.Price);
        return total * (1 - discountPercent / 100);
    }

    public bool IsAvailable => Dishes.All(d => d.IsAvailable)
                               && Dishes.Any();
}