using System;
using System.Collections.Generic;

namespace RestaurantManager.Models;

public partial class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public int? DishId { get; set; }

    public int? MenuId { get; set; }

    public int Quantity { get; set; }

    public virtual Dish? Dish { get; set; }

    public virtual Menu? Menu { get; set; }

    public virtual Order Order { get; set; } = null!;

    public string ItemName => Dish?.Name ?? Menu?.Name ?? "Necunoscut";
}
