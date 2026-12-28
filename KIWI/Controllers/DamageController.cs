using KIWI.Models.IpModels;
using KIWI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.Design;
using System.Data;

namespace KIWI.Controllers
{
    public class DamageController : Controller
    {
        private readonly IItemGroupService _service;

        public DamageController(IItemGroupService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Index()
        {
            Ip_DamageInvoiceFilterModel model = new()
            {
                FromDate = DateTime.Today,
                ToDate = DateTime.Today
            };
            model.Data = Load(model);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Ip_DamageInvoiceFilterModel model)
        {
            if (model.FromDate > model.ToDate)
            {
                ModelState.AddModelError(string.Empty, "From Date cannot be greater than To Date.");
                model.Data = new DataTable();
                return View(model);
            }
            model.InvoiceNo = model.InvoiceNo?.Trim();
            model.Data = Load(model);
            return View(model);
        }

        [HttpGet]
        public IActionResult Create()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;

            ViewBag.CurrentDate = DateTime.Now.ToString("yyyy-MM-dd");
            ViewBag.VoucherType = ToSelectList(_service.GetAllVoucherType(branchId, companyId, 7));
            ViewBag.StockItem = ToSelectList(_service.GetAllStockItem(branchId, companyId));
            ViewBag.Colour = ToSelectList(_service.GetAllColors(branchId, companyId));
            ViewBag.Ledger = ToSelectList(_service.GetAllLedger(branchId, companyId, 2));
            LoadOptions();
            return View(new Ip_DamageInvoice { VoucherDate = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Ip_DamageInvoice model)
        {
            SetContext(model);
            ValidateDetails(model);
            if (!ModelState.IsValid)
            {
                LoadOptions();
                return View(model);
            }

            model.InvoiceNumber = _service.GenerateInvoiceNumber(model.BranchId, "DM");
            model.VoucherDate = DateTime.Now;
            model.TotalQty = model.Details.Sum(x => x.Qty);
            model.TotalAmount = model.Details.Sum(x => x.Amount);

            model.VoucherMasterId = _service.CreateVoucherMaster(new Ip_PurchaseInvoice
            {
                InvoiceNumber = model.InvoiceNumber,
                VoucherTypeId = model.VoucherTypeId,
                LedgerId = model.LedgerId,
                TotalAmount = model.TotalAmount,
                TotalQty = model.TotalQty,
                VoucherDate = model.VoucherDate,
                UserId = model.UserId,
                BranchId = model.BranchId
            });
            if (model.VoucherMasterId <= 0)
            {
                ModelState.AddModelError(string.Empty, "The damage voucher could not be created.");
                LoadOptions();
                return View(model);
            }

            model.DamageMasterId = _service.CreateDamageMaster(model);
            if (model.DamageMasterId <= 0)
            {
                ModelState.AddModelError(string.Empty, "The damage record could not be created.");
                LoadOptions();
                return View(model);
            }

            foreach (Ip_DamageInvoiceDetail detail in model.Details)
                _service.CreateDamageDetail(detail, model.DamageMasterId, model.UserId);

            TempData["SuccessMessage"] = "Damage invoice created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(long id)
        {
            Ip_DamageInvoice? model = _service.GetDamageInvoiceById(id);
            if (model == null) return NotFound();
            LoadOptions();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Ip_DamageInvoice model)
        {
            SetContext(model);
            ValidateDetails(model);
            if (model.DamageMasterId <= 0 || !ModelState.IsValid)
            {
                LoadOptions();
                return View(model);
            }

            model.TotalQty = model.Details.Sum(x => x.Qty);
            model.TotalAmount = model.Details.Sum(x => x.Amount);
            _service.UpdateVoucherMaster(new Ip_PurchaseInvoice
            {
                VoucherMasterId = (int)model.VoucherMasterId,
                LedgerId = model.LedgerId,
                TotalAmount = model.TotalAmount,
                TotalQty = model.TotalQty
            });

            foreach (Ip_DamageInvoiceDetail detail in model.Details)
            {
                if (detail.DamageDetailsId > 0)
                    _service.UpdateDamageDetail(detail, model.UserId);
                else
                    _service.CreateDamageDetail(detail, model.DamageMasterId, model.UserId);
            }

            TempData["SuccessMessage"] = "Damage invoice updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(long id)
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int result = _service.DeleteDamageInvoice(id, branchId);
            TempData[result == 1 ? "SuccessMessage" : "ErrorMessage"] =
                result == 1 ? "Damage invoice deleted successfully." : "Damage invoice could not be deleted.";
            return RedirectToAction(nameof(Index));
        }

        private DataTable Load(Ip_DamageInvoiceFilterModel model)
        {
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            model.IsAdmin = HttpContext.Session.GetInt32("IsAdmin") ?? 0;
            model.CompanyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            return _service.GetAllDamageInvoices(model);
        }

        private void SetContext(Ip_DamageInvoice model)
        {
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
        }

        private void ValidateDetails(Ip_DamageInvoice model)
        {
            model.Details ??= new List<Ip_DamageInvoiceDetail>();
            model.Details = model.Details.Where(x => x.StockItemId > 0 || x.ColorId > 0 || x.Qty > 0 || x.Rate > 0).ToList();
            if (model.VoucherTypeId <= 0) ModelState.AddModelError(nameof(model.VoucherTypeId), "Select a voucher type.");
            if (model.LedgerId <= 0) ModelState.AddModelError(nameof(model.LedgerId), "Select a ledger.");
            if (model.Details.Count == 0) ModelState.AddModelError(string.Empty, "Add at least one damage item.");
            for (int i = 0; i < model.Details.Count; i++)
            {
                Ip_DamageInvoiceDetail detail = model.Details[i];
                if (detail.StockItemId <= 0) ModelState.AddModelError($"Details[{i}].StockItemId", "Select an item.");
                if (detail.ColorId <= 0) ModelState.AddModelError($"Details[{i}].ColorId", "Select a color.");
                if (detail.Qty <= 0) ModelState.AddModelError($"Details[{i}].Qty", "Enter a quantity greater than zero.");
                detail.Amount = detail.Qty * detail.Rate;
            }
        }

        private void LoadOptions()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            ViewBag.VoucherTypes = ToSelectList(_service.GetAllVoucherType(branchId, companyId, 0));
            ViewBag.StockItems = ToSelectList(_service.GetAllStockItem(branchId, companyId));
            ViewBag.Colours = ToSelectList(_service.GetAllColors(branchId, companyId));
            ViewBag.Ledgers = ToSelectList(_service.GetAllLedger(branchId, companyId,0));
        }

        private static List<SelectListItem> ToSelectList(DataTable data)
        {
            return data.Rows.Cast<DataRow>().Select(row => new SelectListItem
            {
                Value = Convert.ToString(row["id"]) ?? string.Empty,
                Text = Convert.ToString(row.Table.Columns.Contains("name") ? row["name"] : row["Name"]) ?? string.Empty
            }).ToList();
        }
    }
}
