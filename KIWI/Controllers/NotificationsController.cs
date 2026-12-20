using Microsoft.AspNetCore.Mvc;
using KIWI.Services;

namespace KIWI.Controllers
{
    public class NotificationsController : Controller
    {
        private readonly IInventoryNotificationService _notificationService;

        public NotificationsController(IInventoryNotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            if (userId <= 0)
                return RedirectToAction("Login", "Account");
            if (companyId <= 0 || branchId <= 0)
                return Forbid();

            return View(_notificationService.GetSummary(companyId, branchId, DateTime.Today));
        }
    }
}
