using KIWI.Models;

namespace KIWI.Services
{
    public interface IInventoryNotificationService
    {
        InventoryNotificationSummary GetSummary(int companyId, int branchId, DateTime today);
    }
}
