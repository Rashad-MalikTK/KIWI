using Microsoft.Data.SqlClient;
using KIWI.Models;
using System.Data;

namespace KIWI.Services
{
    public class InventoryNotificationService : IInventoryNotificationService
    {
        private const int LowStockThreshold = 3;
        private readonly IDbHelper _dbHelper;

        public InventoryNotificationService(IDbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public InventoryNotificationSummary GetSummary(int companyId, int branchId, DateTime today)
        {
            int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
            DateTime weekEnd = today.Date.AddDays(-daysSinceMonday);
            DateTime weekStart = weekEnd.AddDays(-7);

            DataTable lowStockData = _dbHelper.ExecuteDataTable("SP_Notifications_GetLowStock", new[]
            {
                new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId },
                new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId },
                new SqlParameter("@Threshold", SqlDbType.Int) { Value = LowStockThreshold }
            });

            DataTable bestSellerData = _dbHelper.ExecuteDataTable("SP_Notifications_GetLastWeekTopSellingItem", new[]
            {
                new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId },
                new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId },
                new SqlParameter("@WeekStart", SqlDbType.DateTime2) { Value = weekStart },
                new SqlParameter("@WeekEnd", SqlDbType.DateTime2) { Value = weekEnd }
            });

            var summary = new InventoryNotificationSummary
            {
                LowStockThreshold = LowStockThreshold,
                WeekStart = weekStart,
                WeekEnd = weekEnd,
                LowStockItems = lowStockData.Rows.Cast<DataRow>().Select(row => new LowStockNotificationItem
                {
                    StockItemId = Convert.ToInt32(row["StockItemId"]),
                    ItemName = Convert.ToString(row["ItemName"]) ?? string.Empty,
                    AvailableQuantity = Convert.ToInt32(row["AvailableQuantity"])
                }).ToList()
            };

            if (bestSellerData.Rows.Count > 0)
            {
                DataRow row = bestSellerData.Rows[0];
                summary.LastWeekBestSeller = new TopSellingNotificationItem
                {
                    StockItemId = Convert.ToInt32(row["StockItemId"]),
                    ItemName = Convert.ToString(row["ItemName"]) ?? string.Empty,
                    QuantitySold = Convert.ToInt32(row["QuantitySold"])
                };
            }

            return summary;
        }
    }
}
