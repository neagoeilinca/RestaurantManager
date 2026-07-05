using System;
using System.Collections.Generic;

namespace RestaurantManager.Models;

public partial class Allergen
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Dish> Dishes { get; set; } = new List<Dish>();
}
