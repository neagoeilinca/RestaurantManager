using System;
using System.Collections.Generic;

namespace RestaurantManager.Models;

public partial class DishImage
{
    public int Id { get; set; }

    public int DishId { get; set; }

    public string ImagePath { get; set; } = null!;

    public virtual Dish Dish { get; set; } = null!;
}
