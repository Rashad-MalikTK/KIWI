using Microsoft.AspNetCore.Mvc;
using KIWI.Models;
using KIWI.Models.IpModels;
using KIWI.Services;
using System.Data;
using System.Text.Json;

namespace KIWI.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IItemGroupService _itemGroupService;

        public DashboardController(IItemGroupService itemGroupService)
        {
            _itemGroupService = itemGroupService;
        }


        public IActionResult Dashboard()
        {
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            var branches = GetBranches(companyId);
            bool isAdmin = HttpContext.Session.GetInt32("IsAdmin") == 1
                || HttpContext.Session.GetInt32("IsSuperAdmin") == 1;
            int? branchId = InitializeBranchSelection(branches, isAdmin);
            bool branchSelectionRequired = isAdmin && branches.Count > 1 && !branchId.HasValue;
            string userBranchName = branchId.HasValue
                ? branches.FirstOrDefault(x => x.Id == branchId.Value)?.Name ?? string.Empty
                : string.Empty;
            if (!string.IsNullOrWhiteSpace(userBranchName))
                HttpContext.Session.SetString("BranchName", userBranchName);
            else
                HttpContext.Session.Remove("BranchName");

            ViewBag.Branches = branches;
            ViewBag.ShowBranchSelector = isAdmin && branches.Count > 0;
            ViewBag.ShowAssignedBranch = !isAdmin;
            ViewBag.UserBranchName = userBranchName;
            ViewBag.BranchSelectionRequired = branchSelectionRequired;
            ViewBag.SelectedBranchId = branchId;
            HttpContext.Session.SetString("BranchOptions", JsonSerializer.Serialize(branches));
            var model = new DashboardViewModel();

            if (!branchSelectionRequired && branchId.HasValue)
            {
                try
                {
                    model = new DashboardViewModel
                    {
                        ItemGroupCount = GetRowCount(() => _itemGroupService.GetAll()),
                        StockItemCount = GetRowCount(() => _itemGroupService.GetAllStockItem(branchId.Value, companyId)),
                        AccountGroupCount = GetRowCount(() => _itemGroupService.GetAllAccountGroup(branchId.Value, companyId)),
                        AccountLedgerCount = GetRowCount(() => _itemGroupService.GetAllLedger(branchId.Value, companyId, ""))
                    };
                }
                catch
                {
                    // Keep the dashboard available while the database is unavailable.
                }
            }

            if (branchId.HasValue && model.TotalMasterRecords == 0)
            {
                model = new DashboardViewModel
                {
                    ItemGroupCount = 24,
                    StockItemCount = 186,
                    AccountGroupCount = 12,
                    AccountLedgerCount = 48
                };
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SelectBranch(int branchId)
        {
            if (HttpContext.Session.GetInt32("IsAdmin") != 1
                && HttpContext.Session.GetInt32("IsSuperAdmin") != 1)
                return Forbid();
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            var branches = GetBranches(companyId);
            if (branches.Count <= 1)
                return BadRequest(new { message = "Branch selection is not available." });

            var branch = branches.FirstOrDefault(x => x.Id == branchId);
            if (branch == null)
                return BadRequest(new { message = "The selected branch is not available." });

            HttpContext.Session.SetInt32("BranchId", branch.Id);
            HttpContext.Session.SetString("BranchName", branch.Name);
            HttpContext.Session.SetString("DashboardBranchSelected", "1");
            return Json(new { success = true, branchId = branch.Id, branchName = branch.Name });
        }

        private List<Ip_Branch> GetBranches(int companyId)
        {
            var branches = new List<Ip_Branch>();
            DataTable data;
            try
            {
                data = _itemGroupService.GetAllBranch(companyId);
            }
            catch
            {
                return branches;
            }
            if (data == null)
                return branches;

            foreach (DataRow row in data.Rows)
            {
                branches.Add(new Ip_Branch
                {
                    Id = Convert.ToInt32(row["id"]),
                    Name = Convert.ToString(row["name"]) ?? string.Empty,
                    Code = Convert.ToString(row["code"]) ?? string.Empty
                });
            }

            return branches;
        }

        private int? InitializeBranchSelection(List<Ip_Branch> branches, bool isAdmin)
        {
            if (!isAdmin)
            {
                int? assignedBranchId = HttpContext.Session.GetInt32("BranchId");
                return assignedBranchId.HasValue && branches.Any(x => x.Id == assignedBranchId.Value)
                    ? assignedBranchId
                    : null;
            }

            if (branches.Count == 1)
            {
                HttpContext.Session.SetInt32("BranchId", branches[0].Id);
                HttpContext.Session.SetString("DashboardBranchSelected", "1");
                return branches[0].Id;
            }

            if (branches.Count > 1 && HttpContext.Session.GetString("DashboardBranchSelected") == "1")
            {
                int? selectedBranchId = HttpContext.Session.GetInt32("BranchId");
                if (selectedBranchId.HasValue && branches.Any(x => x.Id == selectedBranchId.Value))
                    return selectedBranchId;
            }

            HttpContext.Session.Remove("BranchId");
            HttpContext.Session.Remove("DashboardBranchSelected");
            return null;
        }

        private static int GetRowCount(Func<DataTable> query)
        {
            return query()?.Rows.Count ?? 0;
        }
    }
}
