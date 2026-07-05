using System;

namespace RestaurantManager.Helpers
{
    public static class AppConfig
    {
        public static decimal OrderDiscountThreshold { get; } = 100.00m;

        public static int OrderDiscountPercent { get; } = 10;

        public static decimal FreeDeliveryThreshold { get; } = 50.00m;

        public static decimal DeliveryFee { get; } = 10.00m;

        public static int FrequencyOrderDays { get; } = 30;

        public static int FrequencyOrderCount { get; } = 5;

        public static decimal LowStockThreshold { get; } = 500.00m;
    }
}