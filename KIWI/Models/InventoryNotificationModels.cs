namespace KIWI.Models
{
    public class LowStockNotificationItem
    {
        public int StockItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
    }

    public class TopSellingNotificationItem
    {
        public int StockItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int QuantitySold { get; set; }
    }

    public class InventoryNotificationSummary
    {
        public int LowStockThreshold { get; set; } = 3;
        public List<LowStockNotificationItem> LowStockItems { get; set; } = new();
        public TopSellingNotificationItem? LastWeekBestSeller { get; set; }
        public DateTime WeekStart { get; set; }
        public DateTime WeekEnd { get; set; }
    }
}
