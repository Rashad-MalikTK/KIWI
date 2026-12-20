using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using KIWI.Models;
using KIWI.Services;
using System.Data;
using System.IO;

namespace KIWI.Controllers
{
    public class TenantManagementController : Controller
    {
        private const long MaxCompanyLogoSize = 5 * 1024 * 1024;
        private readonly ISaasManagementService _service;
        private readonly IWebHostEnvironment _environment;

        public TenantManagementController(ISaasManagementService service, IWebHostEnvironment environment)
        {
            _service = service;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Companies()
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            return View(_service.GetCompanies());
        }

        [HttpGet]
        public IActionResult CreateCompany()
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            LoadPlans();
            return View(new CompanyModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCompany(CompanyModel model)
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid)
            {
                LoadPlans();
                return View(model);
            }

            (string? logoPath, string? uploadError) = await SaveCompanyLogoAsync(model.LogoFile);
            if (uploadError != null)
            {
                ModelState.AddModelError(nameof(model.LogoFile), uploadError);
                LoadPlans();
                return View(model);
            }
            model.LogoPath = logoPath ?? string.Empty;

            int result = _service.CreateCompany(model);
            if (result <= 0)
            {
                if (logoPath != null) DeleteCompanyLogo(logoPath);
                string errorMessage = result == -1
                    ? "This database name is already assigned to another company. Enter a unique database name."
                    : "The selected plan is no longer active. Select an active plan and try again.";
                ModelState.AddModelError(string.Empty, errorMessage);
                LoadPlans();
                return View(model);
            }
            TempData["SuccessMessage"] = "Company created. Create its administrator next.";
            return RedirectToAction(nameof(Companies));
        }

        [HttpGet]
        public IActionResult EditCompany(int id)
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            CompanyModel? model = _service.GetCompany(id);
            if (model == null) return NotFound();
            LoadPlans(includeInactive: true);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCompany(CompanyModel model)
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            CompanyModel? currentCompany = _service.GetCompany(model.Id);
            if (currentCompany == null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.LogoPath = currentCompany.LogoPath;
                LoadPlans(includeInactive: true);
                return View(model);
            }

            (string? newLogoPath, string? uploadError) = await SaveCompanyLogoAsync(model.LogoFile);
            if (uploadError != null)
            {
                ModelState.AddModelError(nameof(model.LogoFile), uploadError);
                model.LogoPath = currentCompany.LogoPath;
                LoadPlans(includeInactive: true);
                return View(model);
            }
            model.LogoPath = newLogoPath ?? currentCompany.LogoPath;

            int result = _service.UpdateCompany(model);
            if (result <= 0)
            {
                if (newLogoPath != null) DeleteCompanyLogo(newLogoPath);
                ModelState.AddModelError(string.Empty, result switch
                {
                    -1 => "This database name is already assigned to another company.",
                    -2 => "The selected plan has fewer user seats than this company currently uses.",
                    _ => "The selected plan is unavailable or the company could not be updated."
                });
                model.LogoPath = currentCompany.LogoPath;
                LoadPlans(includeInactive: true);
                return View(model);
            }

            if (newLogoPath != null) DeleteCompanyLogo(currentCompany.LogoPath);
            TempData["SuccessMessage"] = "Company updated.";
            return RedirectToAction(nameof(Companies));
        }

        [HttpGet]
        public IActionResult Admins()
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            return View(_service.GetAdmins());
        }

        [HttpGet]
        public IActionResult CreateAdmin()
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            LoadCompanies();
            return View(new TenantAdminModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CreateAdmin(TenantAdminModel model)
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid)
            {
                LoadCompanies();
                return View(model);
            }

            int result = _service.CreateAdmin(model);
            if (result <= 0)
            {
                ModelState.AddModelError(string.Empty, "Administrator could not be created. The company may already have an administrator, or the username, email, or mobile number may be in use.");
                LoadCompanies();
                return View(model);
            }
            TempData["SuccessMessage"] = "Company administrator created.";
            return RedirectToAction(nameof(Admins));
        }

        [HttpGet]
        public IActionResult EditAdmin(int id)
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            TenantAdminEditModel? model = _service.GetAdmin(id);
            return model == null ? NotFound() : View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult EditAdmin(TenantAdminEditModel model)
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(model);
            int result = _service.UpdateAdmin(model);
            if (result <= 0)
            {
                ModelState.AddModelError(string.Empty, "Administrator could not be updated. Check that the username, email, and mobile number are unique.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Company administrator updated.";
            return RedirectToAction(nameof(Admins));
        }

        [HttpGet]
        public IActionResult Plans()
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            return View(_service.GetPlans(includeInactive: true));
        }

        [HttpGet]
        public IActionResult CreatePlan()
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            return View(new PlanModel());
        }

        [HttpGet]
        public IActionResult EditPlan(int id)
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            DataRow? row = _service.GetPlans(includeInactive: true).AsEnumerable()
                .FirstOrDefault(item => item.Field<int>("Id") == id);
            if (row == null) return NotFound();
            return View("CreatePlan", new PlanModel
            {
                Id = id,
                Name = Convert.ToString(row["PlanName"]) ?? string.Empty,
                NumberOfUsers = Convert.ToInt32(row["NumberOfUsers"]),
                Amount = Convert.ToDecimal(row["Amount"]),
                Discount = Convert.ToDecimal(row["Discount"]),
                Description = Convert.ToString(row["Description"]) ?? string.Empty,
                IsActive = Convert.ToBoolean(row["IsActive"])
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CreatePlan(PlanModel model)
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(model);

            if (model.Id == 0)
            {
                model.IsActive = true;
            }
            else if (!_service.GetPlans(includeInactive: true).AsEnumerable()
                .Any(row => row.Field<int>("Id") == model.Id))
            {
                return NotFound();
            }
            int result = _service.SavePlan(model);
            if (result <= 0)
            {
                ModelState.AddModelError(string.Empty, "Plan could not be saved.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Plan saved.";
            return RedirectToAction(nameof(Plans));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult TogglePlan(int id, bool isActive)
        {
            if (!RequireSuperAdmin()) return RedirectToAction("Login", "Account");
            _service.SetPlanActive(id, isActive);
            return RedirectToAction(nameof(Plans));
        }

        [HttpGet]
        public IActionResult Branches()
        {
            if (!RequireAdmin(out int companyId)) return RedirectToAction("Login", "Account");
            return View(_service.GetBranches(companyId));
        }

        [HttpGet]
        public IActionResult CreateBranch()
        {
            if (!RequireAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CreateBranch(string name, string code, string address)
        {
            if (!RequireAdmin(out int companyId, out int userId)) return RedirectToAction("Login", "Account");
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
            {
                ModelState.AddModelError(string.Empty, "Branch name and code are required.");
                return View();
            }
            int result = _service.CreateBranch(companyId, userId, name, code, address ?? string.Empty);
            if (result <= 0)
            {
                ModelState.AddModelError(string.Empty, "Branch could not be created. Check that its code is unique.");
                return View();
            }
            TempData["SuccessMessage"] = "Branch created.";
            return RedirectToAction(nameof(Branches));
        }

        [HttpGet]
        public IActionResult EditBranch(int id)
        {
            if (!RequireAdmin(out int companyId)) return RedirectToAction("Login", "Account");
            DataRow? row = _service.GetBranches(companyId).AsEnumerable()
                .FirstOrDefault(item => item.Field<int>("Id") == id);
            if (row == null) return NotFound();
            return View(new TenantBranchModel
            {
                Id = id,
                Name = Convert.ToString(row["Name"]) ?? string.Empty,
                Code = Convert.ToString(row["Code"]) ?? string.Empty,
                Address = Convert.ToString(row["Address"]) ?? string.Empty
            });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult EditBranch(TenantBranchModel model)
        {
            if (!RequireAdmin(out int companyId)) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid) return View(model);
            int result = _service.UpdateBranch(companyId, model);
            if (result <= 0)
            {
                ModelState.AddModelError(string.Empty, "Branch could not be updated. Check that its name and code are unique.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Branch updated.";
            return RedirectToAction(nameof(Branches));
        }

        [HttpGet]
        public IActionResult Users(bool limitReached = false)
        {
            if (!RequireAdmin(out int companyId)) return RedirectToAction("Login", "Account");
            DataTable users = _service.GetUsers(companyId);
            ViewBag.UserLimit = _service.GetCompanyUserLimit(companyId);
            ViewBag.UserCount = CountBillableUsers(users);
            ViewBag.LimitReached = limitReached;
            return View(users);
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            if (!RequireAdmin(out int companyId)) return RedirectToAction("Login", "Account");
            if (!CanAddUser(companyId)) return RedirectToAction(nameof(Users), new { limitReached = true });
            if (_service.GetBranches(companyId).Rows.Count == 0)
            {
                TempData["ErrorMessage"] = "Create a branch before creating users.";
                return RedirectToAction(nameof(Branches));
            }
            LoadBranches(companyId);
            return View(new TenantUserModel { CompanyId = companyId });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CreateUser(TenantUserModel model)
        {
            if (!RequireAdmin(out int companyId)) return RedirectToAction("Login", "Account");
            model.CompanyId = companyId;
            if (!ModelState.IsValid)
            {
                LoadBranches(companyId);
                return View(model);
            }

            int result = _service.CreateUser(model);
            if (result == -1)
            {
                TempData["LimitReached"] = "The active company plan's user limit has been reached. Contact your super administrator to edit the company's plan.";
                return RedirectToAction(nameof(Users), new { limitReached = true });
            }
            if (result <= 0)
            {
                ModelState.AddModelError(string.Empty, "User could not be created. Check the branch, username, email, and mobile number.");
                LoadBranches(companyId);
                return View(model);
            }
            TempData["SuccessMessage"] = "User created.";
            return RedirectToAction(nameof(Users));
        }

        [HttpGet]
        public IActionResult EditUser(int id)
        {
            if (!RequireAdmin(out int companyId)) return RedirectToAction("Login", "Account");
            TenantUserEditModel? model = _service.GetUser(companyId, id);
            if (model == null) return NotFound();
            LoadBranches(companyId);
            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult EditUser(TenantUserEditModel model)
        {
            if (!RequireAdmin(out int companyId)) return RedirectToAction("Login", "Account");
            if (!ModelState.IsValid)
            {
                LoadBranches(companyId);
                return View(model);
            }
            int result = _service.UpdateUser(companyId, model);
            if (result <= 0)
            {
                ModelState.AddModelError(string.Empty, "User could not be updated. Check the branch, username, email, and mobile number.");
                LoadBranches(companyId);
                return View(model);
            }
            TempData["SuccessMessage"] = "User updated.";
            return RedirectToAction(nameof(Users));
        }

        private async Task<(string? RelativePath, string? Error)> SaveCompanyLogoAsync(IFormFile? file)
        {
            if (file == null || file.Length == 0) return (null, null);
            if (file.Length > MaxCompanyLogoSize)
                return (null, "Company logos must be 5 MB or smaller.");

            string extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            byte[] signature = new byte[12];
            await using (Stream input = file.OpenReadStream())
            {
                int bytesRead = await input.ReadAsync(signature.AsMemory());
                bool validImage = extension switch
                {
                    ".png" => bytesRead >= 8 && signature.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
                    ".jpg" or ".jpeg" => bytesRead >= 3 && signature[0] == 255 && signature[1] == 216 && signature[2] == 255,
                    ".gif" => bytesRead >= 6 && (System.Text.Encoding.ASCII.GetString(signature, 0, 6) is "GIF87a" or "GIF89a"),
                    ".webp" => bytesRead >= 12 && System.Text.Encoding.ASCII.GetString(signature, 0, 4) == "RIFF"
                        && System.Text.Encoding.ASCII.GetString(signature, 8, 4) == "WEBP",
                    _ => false
                };
                if (!validImage)
                    return (null, "Choose a valid PNG, JPEG, GIF, or WebP image.");
            }

            string fileName = Guid.NewGuid().ToString("N") + extension;
            string relativePath = "/uploads/company-logos/" + fileName;
            string webRootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            string logoDirectory = Path.Combine(webRootPath, "uploads", "company-logos");
            Directory.CreateDirectory(logoDirectory);
            string destinationPath = Path.Combine(logoDirectory, fileName);
            await using (FileStream output = new(destinationPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            await using (Stream input = file.OpenReadStream())
            {
                await input.CopyToAsync(output);
            }

            return (relativePath, null);
        }

        private void DeleteCompanyLogo(string? relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath)) return;

            string webRootPath = _environment.WebRootPath ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
            string logoDirectory = Path.GetFullPath(Path.Combine(webRootPath, "uploads", "company-logos")) + Path.DirectorySeparatorChar;
            string candidatePath = Path.GetFullPath(Path.Combine(webRootPath, relativePath.TrimStart('/', '\\').Replace('/', Path.DirectorySeparatorChar)));
            if (candidatePath.StartsWith(logoDirectory, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(candidatePath))
                System.IO.File.Delete(candidatePath);
        }

        private bool CanAddUser(int companyId)
        {
            int userLimit = _service.GetCompanyUserLimit(companyId);
            return userLimit > 0 && CountBillableUsers(_service.GetUsers(companyId)) < userLimit;
        }

        private static int CountBillableUsers(DataTable users) => users.AsEnumerable()
            .Count(row => !Convert.ToBoolean(row["IsAdmin"]));

        private bool RequireSuperAdmin() => HttpContext.Session.GetInt32("IsSuperAdmin") == 1;

        private bool RequireAdmin() => RequireAdmin(out _, out _);

        private bool RequireAdmin(out int companyId) => RequireAdmin(out companyId, out _);

        private bool RequireAdmin(out int companyId, out int userId)
        {
            companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            return HttpContext.Session.GetInt32("IsAdmin") == 1 && companyId > 0 && userId > 0;
        }

        private void LoadPlans(bool includeInactive = false) => ViewBag.PlanList = new SelectList(_service.GetPlans(includeInactive).AsEnumerable()
            .Select(row => new { Id = row.Field<int>("Id"), Name = row.Field<string>("PlanName") }), "Id", "Name");

        private void LoadCompanies() => ViewBag.CompanyList = new SelectList(_service.GetCompanies().AsEnumerable()
            .Select(row => new { Id = row.Field<int>("Id"), Name = row.Field<string>("CompanyName") }), "Id", "Name");

        private void LoadBranches(int companyId) => ViewBag.BranchList = new SelectList(_service.GetBranches(companyId).AsEnumerable()
            .Select(row => new { Id = row.Field<int>("Id"), Name = row.Field<string>("Name") }), "Id", "Name");
    }
}
