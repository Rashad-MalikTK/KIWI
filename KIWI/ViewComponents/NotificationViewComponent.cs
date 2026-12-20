using Microsoft.AspNetCore.Mvc;
using KIWI.Models;
using KIWI.Services;

namespace KIWI.ViewComponents
{
    public class NotificationViewComponent : ViewComponent
    {
        private readonly IInventoryNotificationService _notificationService;

        public NotificationViewComponent(IInventoryNotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public IViewComponentResult Invoke()
        {
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            var summary = userId > 0 && companyId > 0 && branchId > 0
                ? _notificationService.GetSummary(companyId, branchId, DateTime.Today)
                : new InventoryNotificationSummary();

            return View(summary);
        }
    }
}
