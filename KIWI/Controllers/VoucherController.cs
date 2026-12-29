using KIWI.Models;
using KIWI.Models.IpModels;
using KIWI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.Design;
using System.Data;
using static KIWI.Models.IpModels.Common;

namespace KIWI.Controllers
{
    public class VoucherController : Controller
    {
        private readonly IItemGroupService _Voucherservice;
        private readonly ISaasManagementService _saasManagementService;

        public VoucherController(IItemGroupService Voucherservice, ISaasManagementService saasManagementService)
        {
            _Voucherservice = Voucherservice;
            _saasManagementService = saasManagementService;
        }

        #region Payment

        [HttpGet]
        public IActionResult Payment()
        {
            var today = DateTime.Today;
            var model = new IP_PurchaseInvoiceFilterModel
            {
                FromDate = new DateTime(today.Year, today.Month, 1),
                ToDate = today,
                InvoiceNo = "",
                IsAdmin = HttpContext.Session.GetInt32("IsAdmin") ?? 0
            };
            return PaymentListView(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Payment(IP_PurchaseInvoiceFilterModel model)
        {
            if (model.ToDate < model.FromDate)
                ModelState.AddModelError(nameof(model.ToDate), "To Date cannot be before From Date.");

            return PaymentListView(model);
        }

        private IActionResult PaymentListView(IP_PurchaseInvoiceFilterModel model)
        {
            if (ModelState.IsValid)
            {
                model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
                model.IsAdmin = HttpContext.Session.GetInt32("IsAdmin") ?? 0;
                model.CompanyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
                DataTable all = _Voucherservice.GetAllPayments(model);
                DataTable filtered = all.Clone();
                string search = model.InvoiceNo?.Trim() ?? "";

                foreach (DataRow row in all.Rows)
                {
                    if (row["transaction_date"] == DBNull.Value) continue;

                    DateTime date = Convert.ToDateTime(row["transaction_date"]).Date;
                    string invoice = Convert.ToString(row["invoice_number"]) ?? "";

                    if (date >= model.FromDate.Date && date <= model.ToDate.Date &&
                        invoice.Contains(search, StringComparison.OrdinalIgnoreCase))
                    {
                        filtered.ImportRow(row);
                    }
                }

                model.Data = filtered;
            }

            return View("~/Views/Voucher/PaymentList.cshtml", model);
        }

        [HttpGet]
        public IActionResult CreatePayment()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 0));
            return View("~/Views/Voucher/Payment.cshtml", new Ip_Payment
            {
                PaymentDate = DateTime.Today,
                PaymentMode = "Cash"
            });
        }

        [HttpGet]
        public IActionResult EditPayment(long id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Payment Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this payment.";
                return RedirectToAction("Payment", "Voucher");
            }

            Ip_Payment model = _Voucherservice.GetPaymentById(id);
            if (model == null)
                return NotFound();
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 0));
            return View("~/Views/Voucher/EditPayment.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreatePayment(Ip_Payment model)
        {
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            if (model.CashLedgerId == model.ToLedgerId)
                ModelState.AddModelError(nameof(model.ToLedgerId), "Select a different destination ledger.");

            if (!ModelState.IsValid)
            {
                ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(model.BranchId, companyId, 0));
                return View("~/Views/Voucher/Payment.cshtml", model);
            }

            model.InvoiceNumber = _Voucherservice.GeneratePaymentInvoiceNumber(HttpContext.Session.GetInt32("BranchId") ?? 0, "PM");
            long PaymentId = _Voucherservice.CreatePayment(model, HttpContext.Session.GetInt32("UserId") ?? 0, HttpContext.Session.GetInt32("BranchId") ?? 0);

            List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
            if (PaymentId > 0)
            {
                if (model.CashLedgerId > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = PaymentId;
                    finobj.VoucherTypeId = 0;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.CashLedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.Amount;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.ToLedgerId > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = PaymentId;
                    finobj.VoucherTypeId = 0;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.ToLedgerId;
                    finobj.Credit = model.Amount;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (objfin.Count > 0)
                {
                    foreach (var item in objfin)
                    {
                        long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                    }
                }
            }
            TempData["SuccessMessage"] = "Payment submitted successfully.";
            return RedirectToAction(nameof(Payment));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditPayment(Ip_Payment model)
        {
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            if (model.CashLedgerId == model.ToLedgerId)
                ModelState.AddModelError(nameof(model.ToLedgerId), "Select a different destination ledger.");

            if (!ModelState.IsValid)
            {
                ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(model.BranchId, companyId, 0));
                return View("~/Views/Voucher/EditPayment.cshtml", model);
            }

            bool updated = _Voucherservice.UpdatePayment(model, HttpContext.Session.GetInt32("UserId") ?? 0, HttpContext.Session.GetInt32("BranchId") ?? 0);
            _Voucherservice.DeleteAccountLedgerPosting(model.Id);
            List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
            if (model.CashLedgerId > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.Id;
                finobj.VoucherTypeId = 0;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = model.CashLedgerId;
                finobj.Credit = 0;
                finobj.Debit = model.Amount;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.ToLedgerId > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.Id;
                finobj.VoucherTypeId = 0;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = model.ToLedgerId;
                finobj.Credit = model.Amount;
                finobj.Debit = 0;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (objfin.Count > 0)
            {
                foreach (var item in objfin)
                {
                    long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                }
            }
            TempData[updated ? "SuccessMessage" : "ErrorMessage"] = updated ? "Payment updated successfully." : "Payment could not be updated.";
            return RedirectToAction(nameof(Payment));
        }
        #endregion

        #region Receipt

        [HttpGet]
        public IActionResult Receipt()
        {
            var today = DateTime.Today;
            var model = new IP_PurchaseInvoiceFilterModel
            {
                FromDate = new DateTime(today.Year, today.Month, 1),
                ToDate = today,
                InvoiceNo = "",
                IsAdmin = HttpContext.Session.GetInt32("IsAdmin") ?? 0
            };
            return ReceiptListView(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Receipt(IP_PurchaseInvoiceFilterModel model)
        {
            if (model.ToDate < model.FromDate)
                ModelState.AddModelError(nameof(model.ToDate), "To Date cannot be before From Date.");

            return ReceiptListView(model);
        }

        private IActionResult ReceiptListView(IP_PurchaseInvoiceFilterModel model)
        {
            if (ModelState.IsValid)
            {
                model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
                model.IsAdmin = HttpContext.Session.GetInt32("IsAdmin") ?? 0;
                model.CompanyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
                DataTable all = _Voucherservice.GetAllReceipts(model);
                DataTable filtered = all.Clone();
                string search = model.InvoiceNo?.Trim() ?? "";

                foreach (DataRow row in all.Rows)
                {
                    if (row["transaction_date"] == DBNull.Value) continue;

                    DateTime date = Convert.ToDateTime(row["transaction_date"]).Date;
                    string invoice = Convert.ToString(row["invoice_number"]) ?? "";

                    if (date >= model.FromDate.Date && date <= model.ToDate.Date &&
                        invoice.Contains(search, StringComparison.OrdinalIgnoreCase))
                    {
                        filtered.ImportRow(row);
                    }
                }

                model.Data = filtered;
            }

            return View("~/Views/Voucher/ReceiptList.cshtml", model);
        }


        [HttpGet]
        public IActionResult CreateReceipt()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 0));
            return View("~/Views/Voucher/Receipt.cshtml", new Ip_Receipt
            {
                ReceiptDate = DateTime.Today,
                ReceiptMode = "Cash"
            });
        }

        [HttpGet]
        public IActionResult EditReceipt(long id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Receipt Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this receipt.";
                return RedirectToAction("Receipt", "Voucher");
            }
            Ip_Receipt model = _Voucherservice.GetReceiptById(id);
            if (model == null)
                return NotFound();

            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 0));
            return View("~/Views/Voucher/EditReceipt.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateReceipt(Ip_Receipt model)
        {
            int UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            int BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            if (model.CashLedgerId == model.ToLedgerId)
                ModelState.AddModelError(nameof(model.ToLedgerId), "Select a different destination ledger.");

            if (!ModelState.IsValid)
            {
                ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(BranchId, companyId, 0));
                return View("~/Views/Voucher/Receipt.cshtml", model);
            }

            model.InvoiceNumber = _Voucherservice.GenerateReceiptInvoiceNumber(BranchId, "RC");
            long Receiptid = _Voucherservice.CreateReceipt(model, UserId, BranchId);

            List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
            if (Receiptid > 0)
            {
                if (model.CashLedgerId > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = Receiptid;
                    finobj.VoucherTypeId = 0;
                    finobj.BranchId = BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.CashLedgerId;
                    finobj.Credit = model.Amount;
                    finobj.Debit = 0;
                    finobj.UserId = UserId;
                    objfin.Add(finobj);
                }
                if (model.ToLedgerId > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = Receiptid;
                    finobj.VoucherTypeId = 0;
                    finobj.BranchId = BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.ToLedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.Amount;
                    finobj.UserId = UserId;
                    objfin.Add(finobj);
                }
                if (objfin.Count > 0)
                {
                    foreach (var item in objfin)
                    {
                        long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                    }
                }
            }
            TempData["SuccessMessage"] = "Receipt submitted successfully.";
            return RedirectToAction(nameof(Receipt));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditReceipt(Ip_Receipt model)
        {
            int UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            int BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            if (model.CashLedgerId == model.ToLedgerId)
                ModelState.AddModelError(nameof(model.ToLedgerId), "Select a different destination ledger.");

            if (!ModelState.IsValid)
            {
                int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
                ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(BranchId, companyId, 0));
                return View("~/Views/Voucher/EditReceipt.cshtml", model);
            }

            bool updated = _Voucherservice.UpdateReceipt(model, UserId, BranchId);

            _Voucherservice.DeleteAccountLedgerPosting(model.Id);

            List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
            if (model.Id > 0)
            {
                if (model.CashLedgerId > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.Id;
                    finobj.VoucherTypeId = 0;
                    finobj.BranchId = BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.CashLedgerId;
                    finobj.Credit = model.Amount;
                    finobj.Debit = 0;
                    finobj.UserId = UserId;
                    objfin.Add(finobj);
                }
                if (model.ToLedgerId > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.Id;
                    finobj.VoucherTypeId = 0;
                    finobj.BranchId = BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.ToLedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.Amount;
                    finobj.UserId = UserId;
                    objfin.Add(finobj);
                }
                if (objfin.Count > 0)
                {
                    foreach (var item in objfin)
                    {
                        long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                    }
                }
            }

            TempData[updated ? "SuccessMessage" : "ErrorMessage"] = updated ? "Receipt updated successfully." : "Receipt could not be updated.";
            return RedirectToAction(nameof(Receipt));
        }

        #endregion

        #region PurchaseInvoice
        [HttpGet]
        public IActionResult PurchaseInvoice()
        {
            var model = new IP_PurchaseInvoiceFilterModel
            {
                FromDate = DateTime.Today,
                ToDate = DateTime.Today
            };
            model.Data = LoadPurchaseInvoices(model);
            return View("~/Views/Voucher/PurchaseInvoice.cshtml", model);
        }

        [HttpPost]
        public IActionResult PurchaseInvoice(IP_PurchaseInvoiceFilterModel model)
        {
            if (model.FromDate > model.ToDate)
            {
                ModelState.AddModelError("", "From Date cannot be greater than To Date.");
                model.Data = new DataTable();
                return View("~/Views/Voucher/PurchaseInvoice.cshtml", model);
            }

            model.InvoiceNo = model.InvoiceNo?.Trim();
            model.Data = LoadPurchaseInvoices(model);
            return View("~/Views/Voucher/PurchaseInvoice.cshtml", model);
        }

        private DataTable LoadPurchaseInvoices(IP_PurchaseInvoiceFilterModel model)
        {
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            model.IsAdmin = HttpContext.Session.GetInt32("IsAdmin") ?? 0;
            model.CompanyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;

            return _Voucherservice.GetAllPurchaseInvoice(model);
        }
        [HttpGet]
        public IActionResult CreatePurchaseInvoice()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            ViewBag.CurrentDate = DateTime.Now.ToString("yyyy-MM-dd");
            ViewBag.VoucherType = ToSelectList(_Voucherservice.GetAllVoucherType(branchId, companyId, 2));
            ViewBag.StockItem = ToSelectList(_Voucherservice.GetAllStockItem(branchId, companyId));
            ViewBag.Colour = ToSelectList(_Voucherservice.GetAllColors(branchId, companyId));
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 3));
            ViewBag.CashLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 4));
            ViewBag.BankLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 5));
            return View("~/Views/Voucher/CreatePurchaseInvoice.cshtml");
        }

        [HttpPost]
        public IActionResult CreatePurchaseINvoice(Ip_PurchaseInvoice model)
        {

            model.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            if (model.LedgerId == 0)
            {
                string code = _Voucherservice.GenerateLedgerCode();
                SRVC_PartialLedgerCreate_Model obj = new SRVC_PartialLedgerCreate_Model();
                obj.NewLedgerName = model.NewLedgerName;
                obj.NewLedgerPhone = model.NewLedgerPhone;
                obj.UserId = model.UserId;
                obj.LedgerKind = "Supplier";
                obj.Code = code;
                obj.BranchId = model.BranchId;
                model.LedgerId = _Voucherservice.CreatePartialLedger(obj);
            }
            if (model.LedgerId > 0)
            {
                model.InvoiceNumber = _Voucherservice.GenerateInvoiceNumber(model.BranchId, "PI");
                model.VoucherDate = DateTime.Now;
                long vouchermasterid = _Voucherservice.CreateVoucherMaster(model);
                if (vouchermasterid > 0)
                {
                    model.VoucherMasterId = (int)vouchermasterid;
                    long purchaseinvoicemasterid = _Voucherservice.CreatePurchaseInvoiceMaster(model);
                    if (purchaseinvoicemasterid > 0)
                    {
                        model.PurchaseInvoiceMasterId = purchaseinvoicemasterid;
                        foreach (var item in model.purchaseInvoiceDetails ?? new List<Ip_PurchaseInvoiceDetails>())
                        {
                            item.PurchaseInvoiceDetailsId = _Voucherservice.CreatePurchaseInvoiceDetails(item, purchaseinvoicemasterid, model.UserId);
                        }
                        SRVC_GetVoucherTypeLedgers_Model obj = _Voucherservice.GetVoucherTypeLedgersById(model.VoucherTypeId);

                        #region Accounttransaction
                        List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
                        if (model.TotalAmount > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = model.LedgerId;
                            finobj.Credit = model.TotalAmount;
                            finobj.Debit = 0;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (model.TotalAmount > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = obj.VoucherAccountLedgerId;
                            finobj.Credit = 0;
                            finobj.Debit = model.TotalAmount;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (model.RoundOff > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = model.LedgerId;
                            finobj.Credit = 0;
                            finobj.Debit = model.RoundOff;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (model.RoundOff > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = obj.RoundOffLedgerId;
                            finobj.Credit = model.RoundOff;
                            finobj.Debit = 0;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (model.PaymentAmount > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = model.LedgerId;
                            finobj.Credit = 0;
                            finobj.Debit = model.PaymentAmount;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (model.PaymentAmount > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = model.PaymentLedgerId;
                            finobj.Credit = model.PaymentAmount;
                            finobj.Debit = 0;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }

                        if (objfin.Count > 0)
                        {
                            foreach (var item in objfin)
                            {
                                long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                            }
                        }
                        #endregion
                    }
                }
            }
            return RedirectToAction(nameof(PurchaseInvoice));
        }

        [HttpGet]
        public IActionResult EditPurchaseInvoice(long id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Purchase Invoice Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this purchase invoice.";
                return RedirectToAction("PurchaseInvoice", "Voucher");
            }
            Ip_PurchaseInvoice model = _Voucherservice.GetPurchaseInvoiceDetails(id);
            if (model == null || model.VoucherMasterId == 0)
                return NotFound();
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            ViewBag.VoucherType = ToSelectList(_Voucherservice.GetAllVoucherType(branchId, companyId, 2));
            ViewBag.StockItem = ToSelectList(_Voucherservice.GetAllStockItem(branchId, companyId));
            ViewBag.Colour = ToSelectList(_Voucherservice.GetAllColors(branchId, companyId));
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 3));
            ViewBag.CashLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 4));
            ViewBag.BankLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 5));

            return View("~/Views/Voucher/EditPurchaseInvoice.cshtml", model);
        }

        [HttpPost]
        public IActionResult EditPurchaseInvoice(Ip_PurchaseInvoice model)
        {
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? model.UserId;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? model.BranchId;
            model.VoucherDate = model.VoucherDate == default ? DateTime.Now : model.VoucherDate;


            if (model.VoucherMasterId <= 0 || model.PurchaseInvoiceMasterId <= 0)
            {
                TempData["ErrorMessage"] = "The purchase invoice could not be identified for editing.";
                return RedirectToAction(nameof(PurchaseInvoice));
            }
            if (model.LedgerId == 0)
            {
                string code = _Voucherservice.GenerateLedgerCode();
                SRVC_PartialLedgerCreate_Model obj = new SRVC_PartialLedgerCreate_Model();
                obj.NewLedgerName = model.NewLedgerName;
                obj.NewLedgerPhone = model.NewLedgerPhone;
                obj.UserId = model.UserId;
                obj.LedgerKind = "Supplier";
                obj.Code = code;
                obj.BranchId = model.BranchId;
                model.LedgerId = _Voucherservice.CreatePartialLedger(obj);
            }
            if (model.LedgerId > 0)
            {

                bool result = _Voucherservice.UpdateVoucherMaster(model);
                bool purchaseResult = _Voucherservice.UpdatePurchaseInvoiceMaster(model);
                if (model.purchaseInvoiceDetails != null && model.purchaseInvoiceDetails.Count > 0)
                {

                    List<CommonBarcodePostingIdModel> pidids = _Voucherservice.GetPurchaseInvoiceDetailIds(model.PurchaseInvoiceMasterId);

                    List<long> postedIds = model.purchaseInvoiceDetails
                        .Where(x => x.PurchaseInvoiceDetailsId > 0)
                        .Select(x => x.PurchaseInvoiceDetailsId)
                        .ToList();
                    List<CommonBarcodePostingIdModel> missingRows = pidids
                        .Where(x => !postedIds.Contains(x.Id))
                        .ToList();

                    foreach (var missing in missingRows)
                    {
                        _Voucherservice.DeletePurchaseInvoiceDetails(missing.Id);
                    }
                    foreach (var item in model.purchaseInvoiceDetails)
                    {
                        if (item.PurchaseInvoiceDetailsId == 0)
                        {
                            item.PurchaseInvoiceDetailsId = _Voucherservice.CreatePurchaseInvoiceDetails(item, model.PurchaseInvoiceMasterId, model.UserId);
                        }
                        else
                        {
                            bool detailsResult = _Voucherservice.UpdatePurchaseInvoiceDetails(item);
                        }
                    }
                }
                _Voucherservice.DeleteAccountLedgerPosting(model.VoucherMasterId);

                SRVC_GetVoucherTypeLedgers_Model obj = _Voucherservice.GetVoucherTypeLedgersById(model.VoucherTypeId);

                #region Accounttransaction
                List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
                if (model.TotalAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = model.TotalAmount;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.TotalAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = obj.VoucherAccountLedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.TotalAmount;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.RoundOff > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.RoundOff;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.RoundOff > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = obj.RoundOffLedgerId;
                    finobj.Credit = model.RoundOff;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.PaymentAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.PaymentAmount;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.PaymentAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.PaymentLedgerId;
                    finobj.Credit = model.PaymentAmount;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (objfin.Count > 0)
                {
                    foreach (var item in objfin)
                    {
                        long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                    }
                }
                #endregion 
            }
            return RedirectToAction("PurchaseInvoice");
        }
        #endregion

        #region SalesInvoice
        [HttpGet]
        public IActionResult SalesInvoice()
        {
            var model = new IP_SalesInvoiceFilterModel
            {
                FromDate = DateTime.Today,
                ToDate = DateTime.Today
            };

            model.Data = LoadInvoices(model);
            return View("~/Views/Voucher/SalesInvoice.cshtml", model);
        }

        [HttpPost]
        public IActionResult SalesInvoice(IP_SalesInvoiceFilterModel model)
        {
            if (model.FromDate > model.ToDate)
            {
                ModelState.AddModelError("", "From Date cannot be greater than To Date.");
                model.Data = new DataTable();
                return View("~/Views/Voucher/SalesInvoice.cshtml", model);
            }
            model.InvoiceNo = model.InvoiceNo?.Trim();
            model.Data = LoadInvoices(model);
            return View("~/Views/Voucher/SalesInvoice.cshtml", model);
        }

        private DataTable LoadInvoices(IP_SalesInvoiceFilterModel model)
        {
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            model.IsAdmin = HttpContext.Session.GetInt32("IsAdmin") ?? 0;
            model.CompanyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;

            return _Voucherservice.GetAllSalesInvoice(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteSalesInvoice(long id)
        {
            Cls_Common permission = new Cls_Common();
            if (!permission.HasPermission(HttpContext.Session, "Sales Invoice Delete"))
            {
                TempData["ErrorMessage"] = "You have no permission to delete this sales invoice.";
                return RedirectToAction(nameof(SalesInvoice));
            }

            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            if (id <= 0 || branchId <= 0)
            {
                TempData["ErrorMessage"] = "The sales invoice could not be identified for deletion.";
                return RedirectToAction(nameof(SalesInvoice));
            }

            int result = _Voucherservice.DeleteSalesInvoice(id, branchId);
            if (result == 1)
                TempData["SuccessMessage"] = "Sales invoice deleted successfully.";
            else if (result == -1)
                TempData["ErrorMessage"] = "This invoice cannot be deleted because a later stock movement already uses one of its items.";
            else
                TempData["ErrorMessage"] = "The sales invoice was not found in your branch.";

            return RedirectToAction(nameof(SalesInvoice));
        }

        [HttpGet]
        public IActionResult PrintSalesInvoice(long id)
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            if (branchId <= 0)
                return Forbid();

            SalesInvoicePrintModel? model = _saasManagementService.GetSalesInvoicePrint(branchId, id);
            if (model == null)
                return NotFound();

            string viewPath = model.TemplateName switch
            {
                "salesinvoicetemplate1" => "~/Views/Voucher/salesinvoicetemplate1.cshtml",
                _ => string.Empty
            };
            if (string.IsNullOrEmpty(viewPath))
                return NotFound("The selected sales invoice template is not available.");

            return View(viewPath, model);
        }

        [HttpGet]
        public IActionResult EditSalesInvoice(long id)
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;

            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Sales Invoice Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this sales invoice.";
                return RedirectToAction("SalesInvoice", "Voucher");
            }
            Ip_SalesInvoice model = _Voucherservice.GetSalesInvoiceDetails(id);
            if (model == null)
                return NotFound();

            ViewBag.VoucherType = ToSelectList(_Voucherservice.GetAllVoucherType(branchId, companyId, 1));
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 2));
            ViewBag.StockItem = ToSelectList(_Voucherservice.GetAllStockItem(branchId, companyId));
            ViewBag.Colour = ToSelectList(_Voucherservice.GetAllColors(branchId, companyId));
            ViewBag.CashLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 4));
            ViewBag.BankLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 5));
            return View("~/Views/Voucher/EditSalesInvoice.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSalesInvoice(Ip_SalesInvoice model)
        {
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? model.UserId;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? model.BranchId;
            model.VoucherDate = model.VoucherDate == default ? DateTime.Now : model.VoucherDate;
            if (model.VoucherMasterId <= 0 || model.SalesInvoiceMasterId <= 0)
            {
                TempData["ErrorMessage"] = "The sales invoice could not be identified for editing.";
                return RedirectToAction(nameof(SalesInvoice));
            }
            if (model.LedgerId == 0)
            {
                string code = _Voucherservice.GenerateLedgerCode();
                SRVC_PartialLedgerCreate_Model obj1 = new SRVC_PartialLedgerCreate_Model();
                obj1.NewLedgerName = model.NewLedgerName;
                obj1.NewLedgerPhone = model.NewLedgerPhone;
                obj1.UserId = model.UserId;
                obj1.LedgerKind = "Customer";
                obj1.Code = code;
                obj1.BranchId = model.BranchId;
                model.LedgerId = _Voucherservice.CreatePartialLedger(obj1);
            }

            if (model.LedgerId>0)
            {
                var voucher = new Ip_PurchaseInvoice
                {
                    InvoiceNumber = model.InvoiceNumber,
                    VoucherTypeId = model.VoucherTypeId,
                    LedgerId = model.LedgerId,
                    TotalAmount = model.TotalAmount,
                    TotalQty = model.TotalQty,
                    VoucherDate = model.VoucherDate,
                    UserId = model.UserId,
                    BranchId = model.BranchId,
                    RoundOff = model.RoundOff,
                    PaymentMode = model.PaymentMode,
                    PaymentLedgerId = model.PaymentLedgerId,
                    PaymentAmount = model.PaymentAmount,
                    VoucherMasterId = (int)model.VoucherMasterId
                };
                if (!_Voucherservice.UpdateVoucherMaster(voucher))
                {
                    TempData["ErrorMessage"] = "The sales invoice could not be updated.";
                    return RedirectToAction(nameof(SalesInvoice));
                }
                if (!_Voucherservice.UpdateSalesInvoiceMaster(model))
                {
                    TempData["ErrorMessage"] = "The sales invoice could not be updated.";
                    return RedirectToAction(nameof(SalesInvoice));
                }
                List<CommonBarcodePostingIdModel> pidids = _Voucherservice.GetSalesInvoiceDetailIds(model.SalesInvoiceMasterId);

                List<long> postedIds = model.SalesInvoiceDetails
                    .Where(x => x.SalesInvoiceDetailsId > 0)
                    .Select(x => x.SalesInvoiceDetailsId)
                    .ToList();
                List<CommonBarcodePostingIdModel> missingRows = pidids
                    .Where(x => !postedIds.Contains(x.Id))
                    .ToList();

                foreach (var missing in missingRows)
                {
                    _Voucherservice.DeleteSalesInvoiceDetails(missing.Id);
                }
                foreach (var item in model.SalesInvoiceDetails ?? new List<Ip_SalesInvoiceDetails>())
                {
                    if (item.SalesInvoiceDetailsId == 0)
                    {
                        item.SalesInvoiceDetailsId = _Voucherservice.CreateSalesInvoiceDetails(item, model.SalesInvoiceMasterId, model.UserId);
                    }
                    else
                    {
                        _Voucherservice.UpdateSalesInvoiceDetails(item, model.UserId);
                    }
                }

                _Voucherservice.DeleteAccountLedgerPosting(model.VoucherMasterId);

                SRVC_GetVoucherTypeLedgers_Model obj = _Voucherservice.GetVoucherTypeLedgersById(model.VoucherTypeId);
                List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
                if (model.TotalAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.TotalAmount;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }

                if (model.TotalAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = obj.VoucherAccountLedgerId;
                    finobj.Credit = model.TotalAmount;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.RoundOff > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = model.RoundOff;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.RoundOff > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = obj.RoundOffLedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.RoundOff;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.PaymentAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = model.PaymentAmount;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.PaymentAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.PaymentLedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.PaymentAmount;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (objfin.Count > 0)
                {
                    foreach (var item in objfin)
                    {
                        long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                    }
                }
                TempData["SuccessMessage"] = "Sales invoice updated successfully."; 
            }
            return RedirectToAction(nameof(SalesInvoice));
        }

        [HttpGet]
        public IActionResult CreateSalesInvoice()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;

            ViewBag.CurrentDate = DateTime.Now.ToString("yyyy-MM-dd");
            ViewBag.VoucherType = ToSelectList(_Voucherservice.GetAllVoucherType(branchId, companyId, 1));
            ViewBag.StockItem = ToSelectList(_Voucherservice.GetAllStockItem(branchId, companyId));
            ViewBag.Colour = ToSelectList(_Voucherservice.GetAllColors(branchId, companyId));
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 2));
            ViewBag.CashLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 4));
            ViewBag.BankLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 5));
            return View("~/Views/Voucher/CreateSalesInvoice.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSalesInvoice(Ip_SalesInvoice model)
        {
            try
            {
                model.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
                model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;

                if (model.LedgerId == 0)
                {
                    string code = _Voucherservice.GenerateLedgerCode();
                    SRVC_PartialLedgerCreate_Model obj = new SRVC_PartialLedgerCreate_Model();
                    obj.NewLedgerName = model.NewLedgerName;
                    obj.NewLedgerPhone = model.NewLedgerPhone;
                    obj.UserId = model.UserId;
                    obj.LedgerKind = "Customer";
                    obj.Code = code;
                    obj.BranchId = model.BranchId;
                    model.LedgerId = _Voucherservice.CreatePartialLedger(obj);
                }
                if (model.LedgerId > 0)
                {
                    model.InvoiceNumber = _Voucherservice.GenerateInvoiceNumber(model.BranchId, "SI");
                    model.VoucherDate = DateTime.Now;

                    var voucher = new Ip_PurchaseInvoice
                    {
                        InvoiceNumber = model.InvoiceNumber,
                        VoucherTypeId = model.VoucherTypeId,
                        LedgerId = model.LedgerId,
                        TotalAmount = model.TotalAmount,
                        TotalQty = model.TotalQty,
                        VoucherDate = model.VoucherDate,
                        UserId = model.UserId,
                        BranchId = model.BranchId,
                        RoundOff = model.RoundOff,
                        PaymentMode = model.PaymentMode,
                        PaymentLedgerId = model.PaymentLedgerId,
                        PaymentAmount = model.PaymentAmount,
                    };

                    model.VoucherMasterId = _Voucherservice.CreateVoucherMaster(voucher);
                    if (model.VoucherMasterId > 0)
                    {
                        model.SalesInvoiceMasterId = _Voucherservice.CreateSalesInvoiceMaster(model);

                        foreach (var item in model.SalesInvoiceDetails ?? new List<Ip_SalesInvoiceDetails>())
                        {
                            item.SalesInvoiceDetailsId = _Voucherservice.CreateSalesInvoiceDetails(item, model.SalesInvoiceMasterId, model.UserId);
                        }

                        SRVC_GetVoucherTypeLedgers_Model obj = _Voucherservice.GetVoucherTypeLedgersById(model.VoucherTypeId);

                        #region Accounttransaction
                        List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
                        if (model.TotalAmount > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = model.LedgerId;
                            finobj.Credit = 0;
                            finobj.Debit = model.TotalAmount;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (model.TotalAmount > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = obj.VoucherAccountLedgerId;
                            finobj.Credit = model.TotalAmount;
                            finobj.Debit = 0;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (model.RoundOff > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = model.LedgerId;
                            finobj.Credit = model.RoundOff;
                            finobj.Debit = 0;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (model.RoundOff > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = obj.RoundOffLedgerId;
                            finobj.Credit = 0;
                            finobj.Debit = model.RoundOff;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (model.PaymentAmount > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = model.LedgerId;
                            finobj.Credit = model.PaymentAmount;
                            finobj.Debit = 0;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (model.PaymentAmount > 0)
                        {
                            Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                            finobj.VoucherMasterId = model.VoucherMasterId;
                            finobj.VoucherTypeId = model.VoucherTypeId;
                            finobj.BranchId = model.BranchId;
                            finobj.DeleteStatus = 0;
                            finobj.LedgerId = model.PaymentLedgerId;
                            finobj.Credit = 0;
                            finobj.Debit = model.PaymentAmount;
                            finobj.UserId = model.UserId;
                            objfin.Add(finobj);
                        }
                        if (objfin.Count > 0)
                        {
                            foreach (var item in objfin)
                            {
                                long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                            }
                        }
                        #endregion
                    }
                }

                if (model.SalesInvoiceMasterId > 0)
                {
                    return Json(new
                    {
                        success = true,
                        salesInvoiceMasterId = model.SalesInvoiceMasterId,
                        invoiceNumber = model.InvoiceNumber
                    });
                }

                return Json(new { success = false, message = "The sales invoice could not be saved." });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                return Json(new
                {
                    success = false,
                    message = "Error while saving. Part of the invoice may be saved, so check the list before trying again."
                });
            }
        }
        #endregion

        #region SalesReturn
        [HttpGet]
        public IActionResult SalesReturn()
        {
            var model = new IP_SalesReturnFilterModel
            {
                FromDate = DateTime.Today,
                ToDate = DateTime.Today
            };

            model.Data = LoadSalesReturn(model);
            return View("~/Views/Voucher/SalesReturn.cshtml", model);
        }
        [HttpPost]
        public IActionResult SalesReturn(IP_SalesReturnFilterModel model)
        {
            if (model.FromDate > model.ToDate)
            {
                ModelState.AddModelError("", "From Date cannot be greater than To Date.");
                model.Data = new DataTable();
                return View("~/Views/Voucher/SalesReturn.cshtml", model);
            }

            model.InvoiceNo = model.InvoiceNo?.Trim();
            model.Data = LoadSalesReturn(model);
            return View("~/Views/Voucher/SalesReturn.cshtml", model);
        }

        private DataTable LoadSalesReturn(IP_SalesReturnFilterModel model)
        {
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            model.IsAdmin = HttpContext.Session.GetInt32("IsAdmin") ?? 0;
            model.CompanyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;

            return _Voucherservice.GetAllSalesReturn(model);
        }

        [HttpGet]
        public IActionResult EditSalesReturn(long id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Sales Return Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this sales return.";
                return RedirectToAction("SalesReturn", "Voucher");
            }
            Ip_SalesReturn model = _Voucherservice.GetSalesReturnById(id);
            if (model == null)
                return NotFound();

            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            ViewBag.VoucherType = ToSelectList(_Voucherservice.GetAllVoucherType(branchId, companyId, 3));
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 2));
            ViewBag.CashLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 4));
            ViewBag.BankLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 5));
            ViewBag.StockItem = ToSelectList(_Voucherservice.GetAllStockItem(branchId, companyId));
            ViewBag.Colour = ToSelectList(_Voucherservice.GetAllColors(branchId, companyId));
            return View("~/Views/Voucher/EditSalesReturn.cshtml", model);
        }

        [HttpGet]
        public IActionResult CreateSalesReturn()
        {
            ViewBag.CurrentDate = DateTime.Now.ToString("yyyy-MM-dd");
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            ViewBag.VoucherType = ToSelectList(_Voucherservice.GetAllVoucherType(branchId, companyId, 3));
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 2));
            ViewBag.CashLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 4));
            ViewBag.BankLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 5));
            ViewBag.StockItem = ToSelectList(_Voucherservice.GetAllStockItem(branchId, companyId));
            ViewBag.Colour = ToSelectList(_Voucherservice.GetAllColors(branchId, companyId));
            return View("~/Views/Voucher/CreateSalesReturn.cshtml");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSalesReturn(Ip_SalesReturn model)
        {
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            model.InvoiceNumber = _Voucherservice.GenerateInvoiceNumber(model.BranchId, "SR");
            model.VoucherDate = DateTime.Now;

            var voucher = new Ip_PurchaseInvoice
            {
                InvoiceNumber = model.InvoiceNumber,
                VoucherTypeId = model.VoucherTypeId,
                LedgerId = model.LedgerId,
                TotalAmount = model.TotalAmount,
                TotalQty = model.TotalQty,
                VoucherDate = model.VoucherDate,
                UserId = model.UserId,
                BranchId = model.BranchId,
                RoundOff = model.RoundOff,
                PaymentMode = model.PaymentMode,
                PaymentLedgerId = model.PaymentLedgerId,
                PaymentAmount = model.PaymentAmount,
            };

            long voucherMasterId = _Voucherservice.CreateVoucherMaster(voucher);
            if (voucherMasterId > 0)
            {
                model.VoucherMasterId = voucherMasterId;
                model.SalesReturnMasterId = _Voucherservice.CreateSalesReturnMaster(model);

                foreach (var item in model.SalesReturnDetails ?? new List<Ip_SalesReturnDetails>())
                {
                    _Voucherservice.CreateSalesReturnDetails(item, model.SalesReturnMasterId, model.UserId);
                }
                SRVC_GetVoucherTypeLedgers_Model obj = _Voucherservice.GetVoucherTypeLedgersById(model.VoucherTypeId);

                #region Accounttransaction
                List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
                if (model.TotalAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = model.TotalAmount;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.TotalAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = obj.VoucherAccountLedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.TotalAmount;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.RoundOff > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.RoundOff;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.RoundOff > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = obj.RoundOffLedgerId;
                    finobj.Credit = model.RoundOff;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.PaymentAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.PaymentAmount;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.PaymentAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.PaymentLedgerId;
                    finobj.Credit = model.PaymentAmount;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (objfin.Count > 0)
                {
                    foreach (var item in objfin)
                    {
                        long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                    }
                }
                #endregion
            }

            return RedirectToAction(nameof(SalesReturn));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSalesReturn(Ip_SalesReturn model)
        {
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? model.UserId;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? model.BranchId;
            model.VoucherDate = DateTime.Now;
            var voucher = new Ip_PurchaseInvoice
            {
                VoucherMasterId = (int)model.VoucherMasterId,
                InvoiceNumber = model.InvoiceNumber,
                VoucherTypeId = model.VoucherTypeId,
                LedgerId = model.LedgerId,
                TotalAmount = model.TotalAmount,
                TotalQty = model.TotalQty,
                VoucherDate = model.VoucherDate,
                UserId = model.UserId,
                BranchId = model.BranchId,
                RoundOff = model.RoundOff,
                PaymentMode = model.PaymentMode,
                PaymentLedgerId = model.PaymentLedgerId,
                PaymentAmount = model.PaymentAmount,
            };
            if (!_Voucherservice.UpdateVoucherMaster(voucher))
            {
                TempData["ErrorMessage"] = "The sales invoice could not be updated.";
                return RedirectToAction(nameof(SalesInvoice));
            }
            if (!_Voucherservice.UpdateSalesReturnMaster(model))
            {
                TempData["ErrorMessage"] = "The sales return could not be updated.";
                return RedirectToAction(nameof(SalesReturn));
            }
            List<CommonBarcodePostingIdModel> pidids = _Voucherservice.GetSalesReturnDetailIds(model.SalesReturnMasterId);

            List<long> postedIds = model.SalesReturnDetails
                .Where(x => x.SalesReturnDetailsId > 0)
                .Select(x => x.SalesReturnDetailsId)
                .ToList();
            List<CommonBarcodePostingIdModel> missingRows = pidids
                .Where(x => !postedIds.Contains(x.Id))
                .ToList();

            foreach (var missing in missingRows)
            {
                _Voucherservice.DeleteSalesReturnDetails(missing.Id);
            }

            foreach (var item in model.SalesReturnDetails ?? new List<Ip_SalesReturnDetails>())
            {
                if (item.SalesReturnDetailsId > 0)
                {
                    _Voucherservice.UpdateSalesReturnDetails(item, model.UserId);
                    continue;
                }
                _Voucherservice.CreateSalesReturnDetails(item, model.SalesReturnMasterId, model.UserId);
            }
            _Voucherservice.DeleteAccountLedgerPosting(model.VoucherMasterId);
            SRVC_GetVoucherTypeLedgers_Model obj = _Voucherservice.GetVoucherTypeLedgersById(model.VoucherTypeId);

            #region Accounttransaction
            List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
            if (model.TotalAmount > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = model.LedgerId;
                finobj.Credit = model.TotalAmount;
                finobj.Debit = 0;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.TotalAmount > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = obj.VoucherAccountLedgerId;
                finobj.Credit = 0;
                finobj.Debit = model.TotalAmount;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.RoundOff > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = model.LedgerId;
                finobj.Credit = 0;
                finobj.Debit = model.RoundOff;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.RoundOff > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = obj.RoundOffLedgerId;
                finobj.Credit = model.RoundOff;
                finobj.Debit = 0;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.PaymentAmount > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = model.LedgerId;
                finobj.Credit = 0;
                finobj.Debit = model.PaymentAmount;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.PaymentAmount > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = model.PaymentLedgerId;
                finobj.Credit = model.PaymentAmount;
                finobj.Debit = 0;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (objfin.Count > 0)
            {
                foreach (var item in objfin)
                {
                    long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                }
            }
            #endregion
            TempData["SuccessMessage"] = "Sales return updated successfully.";
            return RedirectToAction(nameof(SalesReturn));
        }
        #endregion

        #region PurchaseReturn
        [HttpGet]
        public IActionResult PurchaseReturn()
        {
            return LoadPurchaseReturn(new IP_SalesReturnFilterModel
            {
                FromDate = DateTime.Today,
                ToDate = DateTime.Today,
                InvoiceNo = "",
                IsAdmin = HttpContext.Session.GetInt32("IsAdmin") ?? 0
            });
        }

        [HttpPost]
        public IActionResult PurchaseReturn(IP_SalesReturnFilterModel model)
        {
            return LoadPurchaseReturn(model ?? new IP_SalesReturnFilterModel());
        }

        private IActionResult LoadPurchaseReturn(IP_SalesReturnFilterModel model)
        {
            var minValid = new DateTime(2000, 1, 1);
            if (model.FromDate < minValid) model.FromDate = DateTime.Today;
            if (model.ToDate < minValid) model.ToDate = DateTime.Today;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            model.CompanyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            model.InvoiceNo = (model.InvoiceNo ?? "").Trim();
            model.IsAdmin = HttpContext.Session.GetInt32("IsAdmin") ?? 0;
            model.Data = _Voucherservice.GetAllPurchaseReturn(model);
            return View("~/Views/Voucher/PurchaseReturn.cshtml", model);
        }
        [HttpGet]
        public IActionResult CreatePurchaseReturn()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            ViewBag.VoucherType = ToSelectList(_Voucherservice.GetAllVoucherType(branchId, companyId, 4));
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 3));
            ViewBag.CashLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 4));
            ViewBag.BankLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 5));
            ViewBag.StockItem = ToSelectList(_Voucherservice.GetAllStockItem(branchId, companyId));
            ViewBag.Colour = ToSelectList(_Voucherservice.GetAllColors(branchId, companyId));

            return View("~/Views/Voucher/CreatePurchaseReturn.cshtml");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreatePurchaseReturn(Ip_PurchaseReturn model)
        {
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            model.InvoiceNumber = _Voucherservice.GenerateInvoiceNumber(model.BranchId, "PR");
            model.VoucherDate = DateTime.Now;

            var voucher = new Ip_PurchaseInvoice
            {
                InvoiceNumber = model.InvoiceNumber,
                VoucherTypeId = model.VoucherTypeId,
                LedgerId = model.LedgerId,
                TotalAmount = model.TotalAmount,
                TotalQty = model.TotalQty,
                VoucherDate = model.VoucherDate,
                UserId = model.UserId,
                BranchId = model.BranchId,
                RoundOff = model.RoundOff,
                PaymentMode = model.PaymentMode,
                PaymentLedgerId = model.PaymentLedgerId,
                PaymentAmount = model.PaymentAmount,
            };

            model.VoucherMasterId = _Voucherservice.CreateVoucherMaster(voucher);
            if (model.VoucherMasterId > 0)
            {
                model.PurchaseReturnMasterId = _Voucherservice.CreatePurchaseReturnMaster(model);
                foreach (var item in model.PurchaseReturnDetails ?? new List<Ip_PurchaseReturnDetails>())
                {
                    _Voucherservice.CreatePurchaseReturnDetails(item, model.PurchaseReturnMasterId, model.UserId);

                }
                SRVC_GetVoucherTypeLedgers_Model obj = _Voucherservice.GetVoucherTypeLedgersById(model.VoucherTypeId);

                #region Accounttransaction
                List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
                if (model.TotalAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.TotalAmount;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.TotalAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = obj.VoucherAccountLedgerId;
                    finobj.Credit = model.TotalAmount;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.RoundOff > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = model.RoundOff;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.RoundOff > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = obj.RoundOffLedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.RoundOff;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.PaymentAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.LedgerId;
                    finobj.Credit = model.PaymentAmount;
                    finobj.Debit = 0;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (model.PaymentAmount > 0)
                {
                    Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                    finobj.VoucherMasterId = model.VoucherMasterId;
                    finobj.VoucherTypeId = model.VoucherTypeId;
                    finobj.BranchId = model.BranchId;
                    finobj.DeleteStatus = 0;
                    finobj.LedgerId = model.PaymentLedgerId;
                    finobj.Credit = 0;
                    finobj.Debit = model.PaymentAmount;
                    finobj.UserId = model.UserId;
                    objfin.Add(finobj);
                }
                if (objfin.Count > 0)
                {
                    foreach (var item in objfin)
                    {
                        long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                    }
                }
                #endregion
            }
            return RedirectToAction(nameof(PurchaseReturn));
        }

        [HttpGet]
        public IActionResult EditPurchaseReturn(long id)
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Purchase Return Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this purchase return.";
                return RedirectToAction("PurchaseReturn", "Voucher");
            }
            Ip_PurchaseReturn model = _Voucherservice.GetPurchaseReturnById(id);
            if (model == null)
                return NotFound();
            ViewBag.VoucherType = ToSelectList(_Voucherservice.GetAllVoucherType(branchId, companyId, 4));
            ViewBag.Ledger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 3));
            ViewBag.CashLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 4));
            ViewBag.BankLedger = ToSelectList(_Voucherservice.GetAllLedger(branchId, companyId, 5));
            ViewBag.StockItem = ToSelectList(_Voucherservice.GetAllStockItem(branchId, companyId));
            ViewBag.Colour = ToSelectList(_Voucherservice.GetAllColors(branchId, companyId));
            return View("~/Views/Voucher/EditPurchaseReturn.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditPurchaseReturn(Ip_PurchaseReturn model)
        {
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? model.UserId;
            model.BranchId = HttpContext.Session.GetInt32("BranchId") ?? model.BranchId;
            model.VoucherDate = DateTime.Now;
            var voucher = new Ip_PurchaseInvoice
            {
                VoucherMasterId = (int)model.VoucherMasterId,
                InvoiceNumber = model.InvoiceNumber,
                VoucherTypeId = model.VoucherTypeId,
                LedgerId = model.LedgerId,
                TotalAmount = model.TotalAmount,
                TotalQty = model.TotalQty,
                VoucherDate = model.VoucherDate,
                UserId = model.UserId,
                BranchId = model.BranchId,
                RoundOff = model.RoundOff,
                PaymentMode = model.PaymentMode,
                PaymentLedgerId = model.PaymentLedgerId,
                PaymentAmount = model.PaymentAmount,
            };
            if (!_Voucherservice.UpdateVoucherMaster(voucher))
            {
                TempData["ErrorMessage"] = "The sales invoice could not be updated.";
                return RedirectToAction(nameof(SalesInvoice));
            }
            _Voucherservice.UpdatePurchaseReturnMaster(model);
            List<CommonBarcodePostingIdModel> pidids = _Voucherservice.GetPurchaseReturnDetailIds(model.PurchaseReturnMasterId);

            List<long> postedIds = model.PurchaseReturnDetails
                .Where(x => x.PurchaseReturnDetailsId > 0)
                .Select(x => x.PurchaseReturnDetailsId)
                .ToList();
            List<CommonBarcodePostingIdModel> missingRows = pidids
                .Where(x => !postedIds.Contains(x.Id))
                .ToList();

            foreach (var missing in missingRows)
            {
                _Voucherservice.DeletePurchaseReturnDetails(missing.Id);
            }
            foreach (var item in model.PurchaseReturnDetails ?? new List<Ip_PurchaseReturnDetails>())
            {
                if (item.PurchaseReturnDetailsId > 0)
                {
                    _Voucherservice.UpdatePurchaseReturnDetails(item, model.UserId);
                    continue;
                }
                _Voucherservice.CreatePurchaseReturnDetails(item, model.PurchaseReturnMasterId, model.UserId);
            }
            _Voucherservice.DeleteAccountLedgerPosting(model.VoucherMasterId);

            SRVC_GetVoucherTypeLedgers_Model obj = _Voucherservice.GetVoucherTypeLedgersById(model.VoucherTypeId);
            List<Ip_FinanceEntry> objfin = new List<Ip_FinanceEntry>();
            if (model.TotalAmount > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = model.LedgerId;
                finobj.Credit = 0;
                finobj.Debit = model.TotalAmount;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.TotalAmount > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = obj.VoucherAccountLedgerId;
                finobj.Credit = model.TotalAmount;
                finobj.Debit = 0;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.RoundOff > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = model.LedgerId;
                finobj.Credit = model.RoundOff;
                finobj.Debit = 0;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.RoundOff > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = obj.RoundOffLedgerId;
                finobj.Credit = 0;
                finobj.Debit = model.RoundOff;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.PaymentAmount > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = model.LedgerId;
                finobj.Credit = model.PaymentAmount;
                finobj.Debit = 0;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (model.PaymentAmount > 0)
            {
                Ip_FinanceEntry finobj = new Ip_FinanceEntry();
                finobj.VoucherMasterId = model.VoucherMasterId;
                finobj.VoucherTypeId = model.VoucherTypeId;
                finobj.BranchId = model.BranchId;
                finobj.DeleteStatus = 0;
                finobj.LedgerId = model.PaymentLedgerId;
                finobj.Credit = 0;
                finobj.Debit = model.PaymentAmount;
                finobj.UserId = model.UserId;
                objfin.Add(finobj);
            }
            if (objfin.Count > 0)
            {
                foreach (var item in objfin)
                {
                    long AccountpostingId = _Voucherservice.CreateAccountLedgerPosting(item);
                }
            }
            TempData["SuccessMessage"] = "Purchase return updated successfully.";
            return RedirectToAction(nameof(PurchaseReturn));
        }
        #endregion

        #region common
        public static List<SelectListItem> ToSelectList(DataTable dt)
        {
            var list = new List<SelectListItem>();
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new SelectListItem
                    {
                        Value = row["id"].ToString(),
                        Text = row["name"].ToString()
                    });
                }
            }
            return list;
        }
        #endregion
    }
}

