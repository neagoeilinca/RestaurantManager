using System;
using System.Collections.Generic;

namespace RestaurantManager.Models;

public partial class Dish
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public string PortionQuantity { get; set; } = null!;

    public decimal TotalQuantity { get; set; }

    public int CategoryId { get; set; }

    public string QuantityUnit { get; set; } = null!;

    public virtual Category Category { get; set; } = null!;

    public virtual ICollection<DishImage> DishImages { get; set; } = new List<DishImage>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<Allergen> Allergens { get; set; } = new List<Allergen>();

    public virtual ICollection<Menu> Menus { get; set; } = new List<Menu>();

    public bool IsAvailable => TotalQuantity > 0;
}
