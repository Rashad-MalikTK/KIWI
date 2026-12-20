using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using KIWI.Models.IpModels;
using KIWI.Services;
using System.Data;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace KIWI.Controllers
{
    public class AccountController : Controller
    {
        private readonly IItemGroupService _itemGroupService;
        private readonly IThemeSettingsService _themeSettingsService;
        private readonly ISessionTokenService _sessionTokenService;

        public AccountController(IItemGroupService itemGroupService, IThemeSettingsService themeSettingsService,
            ISessionTokenService sessionTokenService)
        {
            _itemGroupService = itemGroupService;
            _themeSettingsService = themeSettingsService;
            _sessionTokenService = sessionTokenService;
        }
        #region Login
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(Ip_Login model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var (userId, passwordHash) = _itemGroupService.ValidateUser(model.Username);
            bool isValid = userId > 0 && !string.IsNullOrWhiteSpace(passwordHash) && BCrypt.Net.BCrypt.Verify(model.Password, passwordHash);
            if (!isValid)
            {
                TempData["ErrorMessage"] = "Invalid username or password.";
                return View(model);
            }

            UserSession user = _itemGroupService.GetUserById(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Unable to load user details.";
                return View(model);
            }

            int modeType = _themeSettingsService.GetOrCreateModeType(user.UserId);
            var permissions = _itemGroupService.GetUserPermissions(user.UserId);
            string token = Guid.NewGuid().ToString("N");
            int claimResult = _sessionTokenService.Claim(userId, token, model.ForceLogin);
            if (claimResult == 2)
            {
                ViewBag.ActiveSessionConflict = true;
                ModelState.Clear();
                return View(model);
            }
            if (claimResult != 1)
            {
                TempData["ErrorMessage"] = "A login session could not be established. Please try again.";
                return View(model);
            }

            HttpContext.Session.Clear();
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetInt32("BranchId", user.BranchId);
            if (user.BranchId > 0)
            {
                Ip_Branch branch = _itemGroupService.GetBranchById(user.BranchId);
                if (branch != null)
                    HttpContext.Session.SetString("BranchName", branch.Name);
            }
            HttpContext.Session.SetInt32("CompanyId", user.CompanyId);
            HttpContext.Session.SetInt32("IsAdmin", user.IsAdmin ? 1 : 0);
            HttpContext.Session.SetInt32("IsSuperAdmin", user.IsSuperAdmin ? 1 : 0);
            HttpContext.Session.SetInt32("ModeType", modeType);
            HttpContext.Session.SetString("TokenNumber", token);
            HttpContext.Session.SetString("User", JsonSerializer.Serialize(user));
            HttpContext.Session.SetString("Permissions", JsonSerializer.Serialize(permissions));
            return RedirectToAction("Dashboard", "Dashboard");
        }
        #endregion

        #region User Registeration
        [HttpGet]
        public IActionResult UserRegister() => RedirectToAction(nameof(Login));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UserRegisterSubmit(Ip_Register model) => RedirectToAction(nameof(Login));

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            string? token = HttpContext.Session.GetString("TokenNumber");
            if (userId.HasValue && !string.IsNullOrWhiteSpace(token))
                _sessionTokenService.Release(userId.Value, token);
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
        #endregion
    }
}
