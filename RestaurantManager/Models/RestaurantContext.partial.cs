using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace RestaurantManager.Models
{
    public partial class RestaurantContext
    {
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Dish>(entity =>
            {
                entity.Ignore(e => e.IsAvailable);
                entity.Property(e => e.QuantityUnit)
                      .HasMaxLength(10)
                      .HasDefaultValue("g");
            });

            modelBuilder.Entity<Menu>(entity =>
            {
                entity.Ignore(e => e.IsAvailable);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.Ignore(e => e.FullName);
            });

            modelBuilder.Entity<Order>(entity =>
            {
                entity.Ignore(e => e.IsActive);
            });

            modelBuilder.Entity<OrderItem>(entity =>
            {
                entity.Ignore(e => e.ItemName);
            });
        }
    }
}
