using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using KIWI.Models;
using KIWI.Models.IpModels;
using KIWI.Services;
using System.Data;
using System.Diagnostics.Metrics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace KIWI.Controllers
{
    public class MasterController : Controller
    {
        private readonly IItemGroupService _itemGroupService;
        private readonly ISaasManagementService _saasManagementService;

        public MasterController(IItemGroupService itemGroupService, ISaasManagementService saasManagementService)
        {
            _itemGroupService = itemGroupService;
            _saasManagementService = saasManagementService;
        }

        #region Branch
        [HttpGet]
        public IActionResult Branch()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            DataTable data = _itemGroupService.GetAllBranch();
            return View("~/Views/Master/Branch.cshtml", data);
        }

        [HttpGet]
        public IActionResult CreateBranch()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            return View("~/Views/Master/CreateBranch.cshtml");
        }

        [HttpPost]
        public IActionResult CreateBranch(Ip_Branch input)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View("~/Views/Master/CreateBranch.cshtml", input);

            try
            {
                input.UserId = userId.Value;
                int result = _itemGroupService.CreateBranch(input);
                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Branch created.";
                    return RedirectToAction("Branch");
                }
                else if (result == -1)
                {
                    TempData["ErrorMessage"] = "Branch name already exist.";
                    return View("~/Views/Master/EditBranch.cshtml", input);
                }
                else if (result == -2)
                {
                    TempData["ErrorMessage"] = "Branch code already exist.";
                    return View("~/Views/Master/EditBranch.cshtml", input);
                }
                TempData["ErrorMessage"] = "Could not create Branch.";
                return View("~/Views/Master/CreateBranch.cshtml", input);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Something went wrong while creating the Branch.";
                return View("~/Views/Master/CreateBranch.cshtml", input);
            }
        }

        [HttpGet]
        public IActionResult EditBranch(int id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session,"Branch Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this branch.";
                return RedirectToAction("Branch");
            }
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            

            var data = _itemGroupService.GetBranchById(id);
            if (data == null || data.Id == 0)
            {
                TempData["ErrorMessage"] = "Branch not found.";
                return RedirectToAction("Branch");
            }

            return View("~/Views/Master/EditBranch.cshtml", data);
        }

        [HttpPost]
        public IActionResult EditBranch(Ip_Branch input)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View("~/Views/Master/EditBranch.cshtml", input);

            try
            {
                int result = _itemGroupService.UpdateBranch(input);
                if (result > 0)
                {
                    TempData["SuccessMessage"] = "Branch updated.";
                    return RedirectToAction("Branch");
                }
                else if (result==-1)
                {
                    TempData["ErrorMessage"] = "Branch name already exist.";
                    return View("~/Views/Master/EditBranch.cshtml", input);
                }
                else if (result == -2)
                {
                    TempData["ErrorMessage"] = "Branch code already exist.";
                    return View("~/Views/Master/EditBranch.cshtml", input);
                }
                TempData["ErrorMessage"] = "Could not update Branch.";
                return View("~/Views/Master/EditBranch.cshtml", input);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Something went wrong while updating the Branch.";
                return View("~/Views/Master/EditBranch.cshtml", input);
            }
        }

        [HttpPost]
        public IActionResult DeleteBranch(int id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Branch Delete"))
            {
                TempData["ErrorMessage"] = "You have no permission to delete this branch.";
                return RedirectToAction("Branch");
            }
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            try
            {
                int result = _itemGroupService.DeleteBranch(id);

                if (result > 0)
                    TempData["SuccessMessage"] = "Branch deleted.";
                else
                    TempData["ErrorMessage"] = "Could not delete Branch. It may not exist or is in use.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "This Branch is in use and cannot be deleted.";
            }

            return RedirectToAction("Branch");
        }
        #endregion

        #region ItemGroup

        [HttpGet]
        public IActionResult ItemGroup()
        {
            DataTable data = _itemGroupService.GetAll();

            return View(
                "~/Views/Master/ItemGroup.cshtml",
                data);

        }

        [HttpGet]
        public IActionResult CreateItemGroup()
        {
            ViewBag.CurrentDate =
                DateTime.Now.ToString("yyyy-MM-dd");

            return View(
                "~/Views/Master/CreateItemGroup.cshtml");
        }

        [HttpPost]
        public IActionResult CreateItemGroup(Ip_ItemGroup model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Master/CreateItemGroup.cshtml", model);
            }

            model.CreatedDate = DateTime.Now;
            model.UpdatedDate = DateTime.Now;
            model.IsActive = true;
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;

            _itemGroupService.Create(model);

            return RedirectToAction(nameof(ItemGroup));
        }

        public IActionResult EditItemGroup(int id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Item Group Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this item group.";
                return RedirectToAction("ItemGroup");
            }

            DataTable data =
                _itemGroupService.GetById(id);

            if (data.Rows.Count == 0)
            {
                return NotFound();
            }

            DataRow row = data.Rows[0];

            Ip_ItemGroup model = new Ip_ItemGroup
            {
                Id = Convert.ToInt32(row["Id"]),
                Name = row["Name"].ToString(),
                Code = row["Code"].ToString(),
                UserId = Convert.ToInt32(row["user_id"]),
                CreatedDate = Convert.ToDateTime(row["created_date"]),
                IsActive = Convert.ToBoolean(row["is_active"])
            };

            return View(
                "~/Views/Master/EditItemGroup.cshtml",
                model);
        }

        [HttpPost]
        public IActionResult Update(Ip_ItemGroup model)
        {
            if (!ModelState.IsValid)
            {
                return View(
                    "~/Views/Master/EditItemGroup.cshtml",
                    model);
            }

            _itemGroupService.Update(model);

            return RedirectToAction(nameof(ItemGroup));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "ItemGroup Delete"))
            {
                TempData["ErrorMessage"] = "You have no permission to delete this item group.";
                return RedirectToAction("ItemGroup");
            }

            _itemGroupService.Delete(id);

            return RedirectToAction(nameof(ItemGroup));
        }

        #endregion

        #region Item
        [HttpGet]
        public IActionResult Item()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            DataTable data = _itemGroupService.GetAllStockItem(branchId, companyId);


            return View("~/Views/Master/Item.cshtml", data);
        }

        [HttpGet]
        public IActionResult CreateItem()
        {
            ViewBag.ItemGroups = LoadItemGroups();
            ViewBag.DesignStyles = LoadDesignStyles();
            return View("~/Views/Master/CreateItem.cshtml", new Ip_ItemStock
            {
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateItem(Ip_ItemStock model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ItemGroups = LoadItemGroups();
                ViewBag.DesignStyles = LoadDesignStyles();
                return View("~/Views/Master/CreateItem.cshtml", model);
            }

            model.CreatedDate = DateTime.Now;
            model.IsActive = true;
            model.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;

            int result = _itemGroupService.CreateStock(model);
            if (result <= 0)
            {
                TempData["ErrorMessage"] = "Could not create the item.";
                ViewBag.ItemGroups = LoadItemGroups();
                ViewBag.DesignStyles = LoadDesignStyles();
                return View("~/Views/Master/CreateItem.cshtml", model);
            }

            TempData["SuccessMessage"] = "Item created successfully.";
            return RedirectToAction(nameof(Item));
        }

        [HttpGet]
        public IActionResult EditItem(int id)
        {
            Cls_Common common = new Cls_Common();
            if (!common.HasPermission(HttpContext.Session, "Item Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this item.";
                return RedirectToAction(nameof(Item));
            }

            Ip_ItemStock model = _itemGroupService.GetStockItemById(id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Item not found.";
                return RedirectToAction(nameof(Item));
            }

            ViewBag.ItemGroups = LoadItemGroups();
            ViewBag.DesignStyles = LoadDesignStyles();
            return View("~/Views/Master/EditItem.cshtml", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditItem(Ip_ItemStock model)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                ViewBag.ItemGroups = LoadItemGroups();
                ViewBag.DesignStyles = LoadDesignStyles();
                return View("~/Views/Master/EditItem.cshtml", model);
            }

            model.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            int result = _itemGroupService.UpdateStock(model);
            if (result > 0)
            {
                TempData["SuccessMessage"] = "Item updated successfully.";
                return RedirectToAction(nameof(Item));
            }

            TempData["ErrorMessage"] = "Could not update the item.";
            ViewBag.ItemGroups = LoadItemGroups();
            ViewBag.DesignStyles = LoadDesignStyles();
            return View("~/Views/Master/EditItem.cshtml", model);
        }

        private List<SelectListItem> LoadItemGroups()
        {
            var list = new List<SelectListItem>();
            DataTable data = _itemGroupService.GetAll();

            if (data == null)
            {
                return list;
            }

            foreach (DataRow row in data.Rows)
            {
                list.Add(new SelectListItem
                {
                    Value = row["id"].ToString(),
                    Text = row["name"].ToString()
                });
            }

            return list;
        }

        private List<SelectListItem> LoadDesignStyles()
        {
            var list = new List<SelectListItem>();
            DataTable data = _itemGroupService.GetAllDesignStyles();
            foreach (DataRow row in data.Rows)
            {
                list.Add(new SelectListItem
                {
                    Value = row["id"].ToString(),
                    Text = row["name"].ToString()
                });
            }
            return list;
        }
        #endregion

        #region Size
        [HttpGet]
        public IActionResult Size()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            return View("~/Views/Master/Size.cshtml", _itemGroupService.GetAllSizes(branchId, companyId));
        }
        #endregion

        [HttpGet]
        public IActionResult CreateSize() => View("~/Views/Master/CreateSize.cshtml", new Ip_Size());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CreateSize(Ip_Size model)
        {
            if (!ModelState.IsValid) return View("~/Views/Master/CreateSize.cshtml", model);
            model.UserId = CurrentUserId();
            model.CreatedDate = DateTime.Now;
            _itemGroupService.CreateSize(model);
            TempData["SuccessMessage"] = "Size created successfully.";
            return RedirectToAction(nameof(Size));
        }

        [HttpGet]
        public IActionResult EditSize(int id) => View("~/Views/Master/EditSize.cshtml", _itemGroupService.GetSizeById(id));

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult EditSize(Ip_Size model)
        {
            if (!ModelState.IsValid) return View("~/Views/Master/EditSize.cshtml", model);
            _itemGroupService.UpdateSize(model);
            TempData["SuccessMessage"] = "Size updated successfully.";
            return RedirectToAction(nameof(Size));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteSize(int id)
        {
            _itemGroupService.DeleteSize(id);
            return RedirectToAction(nameof(Size));
        }

        [HttpGet]
        public IActionResult Colour()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            return View("~/Views/Master/Colour.cshtml", _itemGroupService.GetAllColors(branchId, companyId));
        }

        [HttpGet]
        public IActionResult CreateColour() => View("~/Views/Master/CreateColour.cshtml", new Ip_Color());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CreateColour(Ip_Color model)
        {
            if (!ModelState.IsValid) return View("~/Views/Master/CreateColour.cshtml", model);
            model.UserId = CurrentUserId();
            model.CreatedDate = DateTime.Now;
            _itemGroupService.CreateColor(model);
            TempData["SuccessMessage"] = "Colour created successfully.";
            return RedirectToAction(nameof(Colour));
        }

        [HttpGet]
        public IActionResult EditColour(int id) => View("~/Views/Master/EditColour.cshtml", _itemGroupService.GetColorById(id));

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult EditColour(Ip_Color model)
        {
            if (!ModelState.IsValid) return View("~/Views/Master/EditColour.cshtml", model);
            _itemGroupService.UpdateColor(model);
            TempData["SuccessMessage"] = "Colour updated successfully.";
            return RedirectToAction(nameof(Colour));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteColour(int id)
        {
            _itemGroupService.DeleteColor(id);
            return RedirectToAction(nameof(Colour));
        }

        [HttpGet]
        public IActionResult DesignStyle()
        {
            return View("~/Views/Master/DesignStyle.cshtml", _itemGroupService.GetAllDesignStyles());
        }

        [HttpGet]
        public IActionResult CreateDesignStyle() => View("~/Views/Master/CreateDesignStyle.cshtml", new Ip_DesignStyle());

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult CreateDesignStyle(Ip_DesignStyle model)
        {
            if (!ModelState.IsValid) return View("~/Views/Master/CreateDesignStyle.cshtml", model);
            model.UserId = CurrentUserId();
            model.CreatedDate = DateTime.Now;
            _itemGroupService.CreateDesignStyle(model);
            TempData["SuccessMessage"] = "Design style created successfully.";
            return RedirectToAction(nameof(DesignStyle));
        }

        [HttpGet]
        public IActionResult EditDesignStyle(int id) => View("~/Views/Master/EditDesignStyle.cshtml", _itemGroupService.GetDesignStyleById(id));

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult EditDesignStyle(Ip_DesignStyle model)
        {
            if (!ModelState.IsValid) return View("~/Views/Master/EditDesignStyle.cshtml", model);
            _itemGroupService.UpdateDesignStyle(model);
            TempData["SuccessMessage"] = "Design style updated successfully.";
            return RedirectToAction(nameof(DesignStyle));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult DeleteDesignStyle(int id)
        {
            _itemGroupService.DeleteDesignStyle(id);
            return RedirectToAction(nameof(DesignStyle));
        }

        private int CurrentUserId() => HttpContext.Session.GetInt32("UserId") ?? 0;
        #region voucher type
        [HttpGet]
        public IActionResult VoucherType()
        {
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            DataTable data = _itemGroupService.GetAllVoucherType(branchId, companyId,0);
            return View("~/Views/Master/VoucherType.cshtml", data);
        }

        [HttpGet]
        public IActionResult CreateVoucherType()
        {
            ViewBag.VoucherTypeMasters = new List<SelectListItem>
                {
                    new SelectListItem { Value = "1", Text = "Sales Invoice" },
                    new SelectListItem { Value = "2", Text = "Purchase Invoice" },
                    new SelectListItem { Value = "3", Text = "Sales Return" },
                    new SelectListItem { Value = "4", Text = "Purchase Return" },
                    new SelectListItem { Value = "5", Text = "payment" },
                    new SelectListItem { Value = "6", Text = "Receipt" },
                };
            ViewBag.SalesLedgers = ToSelectList(_itemGroupService.GetSalesAccountLedgers());
            ViewBag.ServiceLedgers = ToSelectList(_itemGroupService.GetServiceAccountLedgers());
            ViewBag.OtherServiceLedgers = ToSelectList(_itemGroupService.GetOtherServiceAccountLedgers());
            ViewBag.DiscountLedgers = ToSelectList(_itemGroupService.GetDiscountAccountLedgers());
            ViewBag.RoundOffLedgers = ToSelectList(_itemGroupService.GetRoundOffAccountLedgers());
            return View("~/Views/Master/CreateVoucherType.cshtml");
        }
        [HttpPost]
        public IActionResult CreateVoucherType(Ip_VoucherType input)
        {
            input.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            int result = _itemGroupService.CreateVouchertype(input);
            if (result > 0)
            {
                DataTable data = _itemGroupService.GetAllVoucherType(branchId, companyId, 0);
                TempData["SuccessMessage"] = "Voucher type created.";
                return View("~/Views/Master/VoucherType.cshtml", data);
            }
            TempData["ErrorMessage"] = "Could not create voucher type.";
            DataTable existing = _itemGroupService.GetAllVoucherType(branchId, companyId, 0);
            return View("~/Views/Master/VoucherType.cshtml", existing);
        }


        [HttpGet]
        public IActionResult EditVoucherType(int id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Voucher Type Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this voucher type.";
                return RedirectToAction("VoucherType", "Master");
            }
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var model = _itemGroupService.GetVoucherTypeById(id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Voucher Type not found.";
                return RedirectToAction("VoucherType", "Master");
            }

            ViewBag.VoucherTypeMasters = new List<SelectListItem>
                {
                    new SelectListItem { Value = "1", Text = "Sales Invoice" },
                    new SelectListItem { Value = "2", Text = "Purchase Invoice" },
                    new SelectListItem { Value = "3", Text = "Sales Return" },
                    new SelectListItem { Value = "4", Text = "Purchase Return" },
                    new SelectListItem { Value = "5", Text = "payment" },
                    new SelectListItem { Value = "6", Text = "Receipt" },
                };
            ViewBag.SalesLedgers = ToSelectList(_itemGroupService.GetSalesAccountLedgers());
            ViewBag.ServiceLedgers = ToSelectList(_itemGroupService.GetServiceAccountLedgers());
            ViewBag.OtherServiceLedgers = ToSelectList(_itemGroupService.GetOtherServiceAccountLedgers());
            ViewBag.DiscountLedgers = ToSelectList(_itemGroupService.GetDiscountAccountLedgers());
            ViewBag.RoundOffLedgers = ToSelectList(_itemGroupService.GetRoundOffAccountLedgers());
            return View("~/Views/Master/EditVoucherType.cshtml", model);
        }

        [HttpPost]
        public IActionResult EditVoucherType(Ip_VoucherType input)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                ViewBag.VoucherTypeMasters = new List<SelectListItem>
                {
                    new SelectListItem { Value = "1", Text = "Sales Invoice" },
                    new SelectListItem { Value = "2", Text = "Purchase Invoice" },
                    new SelectListItem { Value = "3", Text = "Sales Return" },
                    new SelectListItem { Value = "4", Text = "Purchase Return" },
                    new SelectListItem { Value = "5", Text = "payment" },
                    new SelectListItem { Value = "6", Text = "Receipt" },
                };
                ViewBag.SalesLedgers = ToSelectList(_itemGroupService.GetSalesAccountLedgers());
                ViewBag.ServiceLedgers = ToSelectList(_itemGroupService.GetServiceAccountLedgers());
                ViewBag.OtherServiceLedgers = ToSelectList(_itemGroupService.GetOtherServiceAccountLedgers());
                ViewBag.DiscountLedgers = ToSelectList(_itemGroupService.GetDiscountAccountLedgers());
                ViewBag.RoundOffLedgers = ToSelectList(_itemGroupService.GetRoundOffAccountLedgers());
                return View("~/Views/Master/EditVoucherType.cshtml", input);
            }

            int result = _itemGroupService.UpdateVoucherType(input);
            if (result > 0)
            {
                TempData["SuccessMessage"] = "Voucher Type updated.";
                return RedirectToAction("VoucherType", "Master");
            }

            TempData["ErrorMessage"] = "Could not update Voucher Type.";
            ViewBag.VoucherTypeMasters = new List<SelectListItem>
                {
                    new SelectListItem { Value = "1", Text = "Sales Invoice" },
                    new SelectListItem { Value = "2", Text = "Purchase Invoice" }
                };
            ViewBag.SalesLedgers = ToSelectList(_itemGroupService.GetSalesAccountLedgers());
            ViewBag.ServiceLedgers = ToSelectList(_itemGroupService.GetServiceAccountLedgers());
            ViewBag.OtherServiceLedgers = ToSelectList(_itemGroupService.GetOtherServiceAccountLedgers());
            ViewBag.DiscountLedgers = ToSelectList(_itemGroupService.GetDiscountAccountLedgers());
            ViewBag.RoundOffLedgers = ToSelectList(_itemGroupService.GetRoundOffAccountLedgers());
            return View("~/Views/Master/EditVoucherType.cshtml", input);
        }

        [HttpPost]
        public IActionResult DeleteVoucherType(int id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Voucher Type Delete"))
            {
                TempData["ErrorMessage"] = "You have no permission to delete this voucher type.";
                return RedirectToAction("VoucherType", "Master");
            }
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");
            try
            {
                int result = _itemGroupService.DeleteVoucherType(id);

                if (result > 0)
                    TempData["SuccessMessage"] = "Voucher Type deleted.";
                else
                    TempData["ErrorMessage"] = "Could not delete Voucher Type. It may not exist or is in use.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "This Voucher Type is in use and cannot be deleted.";
            }

            return RedirectToAction("VoucherType", "Master");
        }
        #endregion

        #region UserCredential
        [HttpGet]
        public IActionResult UserCredential()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");
            if (!IsTenantAdmin()) return Forbid();

            HashSet<int> companyUserIds = GetCompanyUserIds();
            List<Ip_UserCredentialUser> users = _itemGroupService.GetCredentialUsers()
                .Where(user => companyUserIds.Contains(user.UserId)).ToList();
            return View("~/Views/Master/UserCredential.cshtml", users);
        }

        [HttpGet]
        public IActionResult UserCredentialDetails(int userId)
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");
            if (!IsTenantAdmin()) return Forbid();

            if (userId <= 0)
            {
                TempData["ErrorMessage"] = "Invalid user selected.";
                return RedirectToAction(nameof(UserCredential));
            }
            if (!IsCompanyUser(userId)) return Forbid();

            Ip_UserCredentialUser? user = _itemGroupService.GetCredentialUsers()
                .FirstOrDefault(item => item.UserId == userId);

            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(UserCredential));
            }

            return View("~/Views/Master/UserCredentialDetails.cshtml", user);
        }

        [HttpGet]
        public IActionResult GetCredentialCategories()
        {
            if (!IsTenantAdmin())
                return Unauthorized(new { success = false, message = "A company administrator session is required." });

            return Json(new { success = true, data = _itemGroupService.GetCredentialCategories() });
        }

        [HttpGet]
        public IActionResult GetCredentialFunctions(string category)
        {
            if (!IsTenantAdmin())
                return Unauthorized(new { success = false, message = "A company administrator session is required." });

            if (string.IsNullOrWhiteSpace(category))
                return BadRequest(new { success = false, message = "Category is required." });

            return Json(new { success = true, data = _itemGroupService.GetCredentialFunctions(category) });
        }

        [HttpGet]
        public IActionResult GetUserCredentials(int userId)
        {
            if (!IsTenantAdmin())
                return Unauthorized(new { success = false, message = "A company administrator session is required." });
            if (userId <= 0)
                return BadRequest(new { success = false, message = "Invalid user." });
            if (!IsCompanyUser(userId)) return Forbid();

            return Json(new { success = true, data = _itemGroupService.GetUserCredentialIds(userId) });
        }

        [HttpPost]
        public IActionResult SaveUserCredentials([FromBody] Ip_UserCredentialSaveRequest request)
        {
            if (!IsTenantAdmin())
                return Unauthorized(new { success = false, message = "A company administrator session is required." });
            if (request == null || request.UserId <= 0)
                return BadRequest(new { success = false, message = "Invalid user." });
            if (!IsCompanyUser(request.UserId)) return Forbid();

            List<int> permissionIds = request.PermissionIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
            bool saved = _itemGroupService.SaveUserCredentials(request.UserId, string.Join(',', permissionIds));
            if (!saved)
                return StatusCode(500, new { success = false, message = "User permissions could not be saved." });

            return Json(new { success = true, message = "User permissions saved successfully." });
        }

        private bool IsTenantAdmin() => HttpContext.Session.GetInt32("IsAdmin") == 1
            && HttpContext.Session.GetInt32("CompanyId") is > 0
            && HttpContext.Session.GetInt32("UserId") is > 0;

        private HashSet<int> GetCompanyUserIds()
        {
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            return _saasManagementService.GetUsers(companyId).AsEnumerable()
                .Select(row => row.Field<int>("UserId")).ToHashSet();
        }

        private bool IsCompanyUser(int userId) => IsTenantAdmin() && GetCompanyUserIds().Contains(userId);
        #endregion

        #region Account group
        [HttpGet]
        public IActionResult AccountGroup()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            DataTable data = _itemGroupService.GetAllAccountGroup(branchId, companyId);
            return View("~/Views/Master/AccountGroup.cshtml", data);
        }

        [HttpGet]
        public IActionResult CreateAccountGroup()
        {
            return View("~/Views/Master/CreateAccountGroup.cshtml");
        }
        [HttpPost]
        public IActionResult CreateAccountGroup(Ip_AccountGroup input)
        {
            try
            {
                int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
                int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
                input.UserId = HttpContext.Session.GetInt32("UserId") ?? 0;
                int result = _itemGroupService.CreateAccountGroup(input);
                if (result > 0)
                {
                    DataTable data = _itemGroupService.GetAllAccountGroup(branchId, companyId);
                    TempData["SuccessMessage"] = "Account Group created.";
                    return View("~/Views/Master/AccountGroup.cshtml", data);
                }
                TempData["ErrorMessage"] = "Could not create Account Group.";
                DataTable existing = _itemGroupService.GetAllAccountGroup(branchId, companyId);
                return View("~/Views/Master/AccountGroup.cshtml", existing);
            }
            catch (Exception)
            {

                throw;
            }
        }

        [HttpGet]
        public IActionResult EditAccountGroup(int id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Account Group Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this account group.";
                return RedirectToAction("AccountGroup");
            }
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            var data = _itemGroupService.GetAccountGroupById(id);
            if (data == null)
            {
                TempData["ErrorMessage"] = "Account Group not found.";
                return RedirectToAction("AccountGroup");
            }
            var model = new Ip_AccountGroup
            {
                Id = data.Id,
                Name = data.Name,
                Code = data.Code,
                AccountNatureId = data.AccountNatureId,
                AccountGroupMasterId = data.AccountGroupMasterId
            };
            return View(model);
        }

        [HttpPost]
        public IActionResult EditAccountGroup(Ip_AccountGroup input)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(input);

            input.UserId = userId.Value;

            int result = _itemGroupService.UpdateAccountGroup(input);
            if (result > 0)
            {
                TempData["SuccessMessage"] = "Account Group updated.";
                return RedirectToAction("AccountGroup");
            }

            TempData["ErrorMessage"] = "Could not update Account Group.";
            return View(input);
        }
        [HttpPost]
        public IActionResult DeleteAccountGroup(int id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Account Group Delete"))
            {
                TempData["ErrorMessage"] = "You have no permission to delete this account group.";
                return RedirectToAction("AccountGroup");
            }
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            try
            {
                int result = _itemGroupService.DeleteAccountGroup(id);

                if (result > 0)
                    TempData["SuccessMessage"] = "Account Group deleted.";
                else
                    TempData["ErrorMessage"] = "Could not delete Account Group. It may not exist or is in use.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "This Account Group is in use and cannot be deleted.";
            }

            return RedirectToAction("AccountGroup");
        }
        #endregion

        #region Account Ledger
        [HttpGet]
        public IActionResult AccountLedger()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            DataTable data = _itemGroupService.GetAllLedger(branchId, companyId, "");
            return View("~/Views/Master/AccountLedger.cshtml", data);
        }

        [HttpGet]
        public IActionResult CreateAccountLedger()
        {
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            ViewBag.AccountGroups = LoadAccountGroups();
            return View("~/Views/Master/CreateAccountLedger.cshtml", new Ip_Ledger());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateAccountLedger(Ip_Ledger input)
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0)
                return RedirectToAction("Login", "Account");

            input.UserId = userId;
            int result = _itemGroupService.CreateLedger(input);

            if (result == 1)
            {
                TempData["ErrorMessage"] = "Ledger Code already exist.";
                ViewBag.AccountGroups = LoadAccountGroups();
                return View("~/Views/Master/CreateAccountLedger.cshtml", input);
            }
            if (result == 2)
            {
                TempData["ErrorMessage"] = "Ledger phone already exist.";
                ViewBag.AccountGroups = LoadAccountGroups();
                return View("~/Views/Master/CreateAccountLedger.cshtml", input);
            }
            if (result == 3)
            {
                TempData["ErrorMessage"] = "Ledger email already exist.";
                ViewBag.AccountGroups = LoadAccountGroups();
                return View("~/Views/Master/CreateAccountLedger.cshtml", input);
            }
            if (result == 0)
            {
                TempData["SuccessMessage"] = "Account Ledger created.";
                return RedirectToAction("AccountLedger");
            }

            TempData["ErrorMessage"] = "Could not create Account Ledger.";
            ViewBag.AccountGroups = LoadAccountGroups();
            return View("~/Views/Master/CreateAccountLedger.cshtml", input);
        }

        private List<SelectListItem> LoadAccountGroups()
        {
            var list = new List<SelectListItem>();
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            DataTable dt = _itemGroupService.GetAllAccountGroup(branchId, companyId);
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


        [HttpGet]
        public IActionResult EditAccountLedger(int id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Account Ledger Update"))
            {
                TempData["ErrorMessage"] = "You have no permission to update this account ledger.";
                return RedirectToAction("AccountLedger", "Master");
            }
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            SRVC_getLedgerById_Model ledger = _itemGroupService.GetLedgerById(id);

            if (ledger == null || ledger.Id == 0)
            {
                TempData["ErrorMessage"] = "Account Ledger not found.";
                return RedirectToAction("AccountLedger");
            }

            var model = new Ip_Ledger
            {
                Id = ledger.Id,
                Name = ledger.Name,
                Code = ledger.Code,
                AccountGroupId = ledger.AccountGroupId,
                AccountGroupName = ledger.AccountGroupName,
                LedgerKind = ledger.LedgerKind,
                Phone = ledger.Phone,
                Email = ledger.Email,
                Address = ledger.Address,
                State = ledger.State,
                GstNumber = ledger.GstNumber,
                IsActive = ledger.IsActive
            };
            int branchId = HttpContext.Session.GetInt32("BranchId") ?? 0;
            int companyId = HttpContext.Session.GetInt32("CompanyId") ?? 0;
            DataTable dt = _itemGroupService.GetAllAccountGroup(branchId, companyId);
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
            ViewBag.AccountGroups = list;
            return View("~/Views/Master/EditAccountLedger.cshtml", model);
        }

        [HttpPost]
        public IActionResult EditAccountLedger(Ip_Ledger input)
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;
            if (userId == 0)
                return RedirectToAction("Login", "Account");
            input.UserId = userId;
            int result = _itemGroupService.UpdateLedger(input);
            if (result > 0)
            {
                TempData["SuccessMessage"] = "Account Ledger updated.";
                return RedirectToAction("AccountLedger");
            }

            TempData["ErrorMessage"] = "Could not update Account Ledger. Code, phone or email may already exist.";
            return View("~/Views/Master/EditAccountLedger.cshtml", input);
        }
        [HttpPost]
        public IActionResult DeleteAccountLedger(int id)
        {
            Cls_Common obj = new Cls_Common();
            if (!obj.HasPermission(HttpContext.Session, "Account Ledger Delete"))
            {
                TempData["ErrorMessage"] = "You have no permission to delete this account ledger.";
                return RedirectToAction("AccountLedger", "Master");
            }
            if (HttpContext.Session.GetInt32("UserId") == null)
                return RedirectToAction("Login", "Account");

            try
            {
                int result = _itemGroupService.DeleteLedger(id);

                if (result > 0)
                    TempData["SuccessMessage"] = "Account Ledger deleted.";
                else
                    TempData["ErrorMessage"] = "Could not delete Account Ledger. It may not exist.";
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "This Account Ledger is in use and cannot be deleted.";
            }

            return RedirectToAction("AccountLedger");
        }
        #endregion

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
    }
}