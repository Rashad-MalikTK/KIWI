using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using KIWI.Models;
using KIWI.Models.IpModels;
using KIWI.Services;

namespace KIWI.Controllers
{
    public class ReportController : Controller
    {
        private readonly IItemGroupService _itemGroupService;

        public ReportController(IItemGroupService itemGroupService)
        {
            _itemGroupService = itemGroupService;
        }

        [HttpGet]
        public IActionResult LedgerReport()
        {
            return View("~/Views/Report/LedgerReport.cshtml", _itemGroupService.GetLedgerReport());
        }

        [HttpGet]
        public IActionResult LedgerDetailedReport(int? ledgerId)
        {

            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Detailed Ledger Report"))
            {
                TempData["ErrorMessage"] = "You have no permission to view Detailed Ledger Report.";
                return View("~/Views/Report/LedgerReport.cshtml", _itemGroupService.GetLedgerReport());
            }
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            List<SelectListItem> ledgers = new List<SelectListItem>();
            var ledgerData = _itemGroupService.GetAllLedger(branchId, companyId, "");

            foreach (System.Data.DataRow row in ledgerData.Rows)
            {
                ledgers.Add(new SelectListItem
                {
                    Value = Convert.ToString(row["id"]),
                    Text = Convert.ToString(row["name"]),
                    Selected = ledgerId.HasValue && Convert.ToInt32(row["id"]) == ledgerId.Value
                });
            }

            ViewBag.Ledgers = ledgers;
            ViewBag.SelectedLedgerId = ledgerId;
            var details = ledgerId.HasValue && ledgerId.Value > 0
                ? _itemGroupService.GetLedgerDetailedReport(ledgerId.Value, branchId, companyId)
                : new List<KIWI.Models.IpModels.Ip_LedgerDetailedReport>();

            return View("~/Views/Report/LedgerDetailedReport.cshtml", details);
        }

        [HttpGet]
        public IActionResult BarcodeTrackingReport()
        {
            return View("~/Views/Report/BarcodeTrackingReport.cshtml", new List<Ip_BarcodeTrackingReport>());
        }

        [HttpPost]
        public IActionResult BarcodeTrackingReport(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                TempData["ErrorMessage"] = "Please enter a barcode to search.";
                return View("~/Views/Report/BarcodeTrackingReport.cshtml", new List<Ip_BarcodeTrackingReport>());
            }

            var report = _itemGroupService.GetBarcodeTrackingReport(barcode);

            if (report == null || report.Count == 0)
            {
                TempData["ErrorMessage"] = "No transactions found for the barcode: " + barcode;
                return View("~/Views/Report/BarcodeTrackingReport.cshtml", new List<Ip_BarcodeTrackingReport>());
            }

            return View("~/Views/Report/BarcodeTrackingReport.cshtml", report);
        }

        [HttpGet]
        public IActionResult StockReport()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            return View("~/Views/Report/StockReport.cshtml", _itemGroupService.GetStockReport(branchId,companyId));
        }

        [HttpGet]
        public IActionResult OutwardReport(DateTime? fromDate, DateTime? toDate, string invoiceNo)
        {
            Cls_Common common = new Cls_Common();
            if (!common.HasPermission(HttpContext.Session, "Outward Report"))
            {
                TempData["ErrorMessage"] = "You have no permission to view Outward Report.";
                return RedirectToAction(nameof(BarcodeTrackingReport));
            }

            DateTime reportFromDate = fromDate?.Date ?? new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime reportToDate = toDate?.Date ?? DateTime.Today;
            ViewBag.FromDate = reportFromDate.ToString("yyyy-MM-dd");
            ViewBag.ToDate = reportToDate.ToString("yyyy-MM-dd");
            ViewBag.InvoiceNo = invoiceNo ?? string.Empty;

            var report = new List<Ip_OutwardReport>();
            if (reportFromDate > reportToDate)
            {
                TempData["ErrorMessage"] = "The From Date cannot be later than the To Date.";
                return View("~/Views/Report/OutwardReport.cshtml", report);
            }

            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            bool isAdmin = HttpContext.Session.GetInt32("IsAdmin") == 1;

            try
            {
                report = _itemGroupService.GetOutwardReport(
                    reportFromDate,
                    reportToDate,
                    invoiceNo,
                    branchId,
                    isAdmin,
                    companyId);
            }
            catch
            {
                TempData["ErrorMessage"] = "The Outward Report could not be loaded.";
            }

            return View("~/Views/Report/OutwardReport.cshtml", report);
        }

        [HttpGet]
        public IActionResult SalesSummaryReport()
        {
            DateTime today = DateTime.Now;
            DateTime firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

            ViewBag.FromDate = firstDayOfMonth;
            ViewBag.ToDate = today;
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            var report = _itemGroupService.GetSalesSummaryReport(firstDayOfMonth, today, branchId, companyId);
            return View("~/Views/Report/SalesSummaryReport.cshtml", report);
        }

        [HttpPost]
        public IActionResult SalesSummaryReport(DateTime fromDate, DateTime toDate)
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            var report = _itemGroupService.GetSalesSummaryReport(fromDate, toDate, branchId, companyId);

            if (report == null || report.Count == 0)
            {
                TempData["ErrorMessage"] = "No sales found for the selected date range.";
            }

            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;

            return View("~/Views/Report/SalesSummaryReport.cshtml", report);
        }

        [HttpGet]
        public IActionResult SalesInvoiceDetails(long id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid invoice ID.";
                return RedirectToAction("SalesSummaryReport");
            }

            var details = _itemGroupService.GetSalesInvoiceDetailsReport(id);

            if (details == null || details.Count == 0)
            {
                TempData["ErrorMessage"] = "No details found for this invoice.";
            }

            ViewBag.SalesInvoiceMasterId = id;

            return View("~/Views/Report/SalesInvoiceDetails.cshtml", details);
        }

        [HttpGet]
        public IActionResult PurchaseSummaryReport()
        {
            DateTime toDate = DateTime.Now;
            DateTime fromDate = new DateTime(toDate.Year, toDate.Month, 1);

            ViewBag.FromDate = fromDate.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate.ToString("yyyy-MM-dd");
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            var report = _itemGroupService.GetPurchaseSummaryReport(fromDate, toDate, branchId, companyId);

            return View("~/Views/Report/PurchaseSummaryReport.cshtml", report);
        }

        [HttpPost]
        public IActionResult PurchaseSummaryReport(string fromDate, string toDate)
        {
            if (!DateTime.TryParse(fromDate, out DateTime parsedFromDate) || !DateTime.TryParse(toDate, out DateTime parsedToDate))
            {
                TempData["ErrorMessage"] = "Invalid date format.";
                return RedirectToAction("PurchaseSummaryReport");
            }
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            var report = _itemGroupService.GetPurchaseSummaryReport(parsedFromDate, parsedToDate, branchId, companyId);

            if (report == null || report.Count == 0)
            {
                TempData["ErrorMessage"] = "No purchases found for the selected date range.";
            }
            ViewBag.FromDate = fromDate;
            ViewBag.ToDate = toDate;

            return View("~/Views/Report/PurchaseSummaryReport.cshtml", report);
        }

        [HttpGet]
        public IActionResult PurchaseInvoiceDetails(long id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid invoice ID.";
                return RedirectToAction("PurchaseSummaryReport");
            }

            var details = _itemGroupService.GetPurchaseInvoiceDetailsReport(id);

            if (details == null || details.Count == 0)
            {
                TempData["ErrorMessage"] = "No details found for this invoice.";
            }

            ViewBag.PurchaseInvoiceMasterId = id;

            return View("~/Views/Report/PurchaseInvoiceDetails.cshtml", details);
        }

        [HttpGet]
        public IActionResult ProfitLossReport(DateTime? fromDate, DateTime? toDate, string? range = "month")
        {
            DateTime today = DateTime.Today;
            DateTime selectedFromDate;
            DateTime selectedToDate;
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            if (string.Equals(range, "today", StringComparison.OrdinalIgnoreCase))
            {
                selectedFromDate = today;
                selectedToDate = today;
            }
            else if (string.Equals(range, "week", StringComparison.OrdinalIgnoreCase))
            {
                int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;
                selectedFromDate = today.AddDays(-daysSinceMonday);
                selectedToDate = today;
            }
            else if (string.Equals(range, "year", StringComparison.OrdinalIgnoreCase))
            {
                selectedFromDate = new DateTime(today.Year, 1, 1);
                selectedToDate = today;
            }
            else if (string.Equals(range, "custom", StringComparison.OrdinalIgnoreCase) && fromDate.HasValue && toDate.HasValue)
            {
                selectedFromDate = fromDate.Value.Date;
                selectedToDate = toDate.Value.Date;
            }
            else
            {
                selectedFromDate = new DateTime(today.Year, today.Month, 1);
                selectedToDate = today;
                range = "month";
            }

            if (selectedFromDate > selectedToDate)
            {
                (selectedFromDate, selectedToDate) = (selectedToDate, selectedFromDate);
            }

            ViewBag.Range = range;
            ViewBag.FromDate = selectedFromDate;
            ViewBag.ToDate = selectedToDate;

            var report = _itemGroupService.GetProfitLossReport(selectedFromDate, selectedToDate, branchId, companyId);
            return View("~/Views/Report/ProfitLossReport.cshtml", report);
        }
    }
}
