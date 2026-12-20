using Microsoft.AspNetCore.Mvc;
using KIWI.Models;
using KIWI.Services;

namespace KIWI.Controllers
{
    public class SettingsController : Controller
    {
        private readonly IThemeSettingsService _themeSettingsService;
        private readonly ISaasManagementService _saasManagementService;

        public SettingsController(IThemeSettingsService themeSettingsService, ISaasManagementService saasManagementService)
        {
            _themeSettingsService = themeSettingsService;
            _saasManagementService = saasManagementService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int modeType = HttpContext.Session.GetInt32("ModeType")
                ?? _themeSettingsService.GetOrCreateModeType(userId.Value);
            HttpContext.Session.SetInt32("ModeType", modeType);

            ViewData["Title"] = "Settings";
            return View(new ThemeSettingsViewModel { ModeType = modeType });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveTheme(int modeType)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Unauthorized(new { message = "Your session has expired. Please sign in again." });
            }
            if (modeType is not (1 or 2))
            {
                return BadRequest(new { message = "Choose a valid theme." });
            }

            _themeSettingsService.SaveModeType(userId.Value, modeType);
            HttpContext.Session.SetInt32("ModeType", modeType);
            return Json(new { modeType });
        }

        [HttpGet]
        public IActionResult SalesInvoiceTemplate()
        {
            if (!TryGetTenantAdmin(out int companyId, out _))
                return Forbid();

            return View(_saasManagementService.GetCompanySalesInvoiceTemplateSettings(companyId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SalesInvoiceTemplate(SalesInvoiceTemplateSettingsModel model)
        {
            if (!TryGetTenantAdmin(out int companyId, out int userId))
                return Forbid();

            if (_saasManagementService.SaveCompanySalesInvoiceTemplate(companyId, userId, model) != 1)
            {
                TempData["ErrorMessage"] = "The invoice template could not be saved. Please select a valid template.";
                return RedirectToAction(nameof(SalesInvoiceTemplate));
            }

            TempData["SuccessMessage"] = "Sales invoice template updated for your company.";
            return RedirectToAction(nameof(SalesInvoiceTemplate));
        }

        private bool TryGetTenantAdmin(out int companyId, out int userId)
        {
            companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            return HttpContext.Session.GetInt32("IsAdmin") == 1
                && HttpContext.Session.GetInt32("IsSuperAdmin") != 1
                && companyId > 0
                && userId > 0;
        }
    }
}
