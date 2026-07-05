using System;
using System.Collections.Generic;

namespace RestaurantManager.Models;

public partial class Order
{
    public int Id { get; set; }

    public string OrderCode { get; set; } = null!;

    public int UserId { get; set; }

    public DateTime OrderDate { get; set; }

    public decimal TotalCost { get; set; }

    public decimal? TransportFee { get; set; }

    public decimal? DiscountApplied { get; set; }

    public string Status { get; set; } = null!;

    public DateTime EstimatedDelivery { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual User User { get; set; } = null!;

    public bool IsActive => Status != "livrata" && Status != "anulata";
}
