using Microsoft.Data.SqlClient;
using KIWI.Models;
using System.Data;

namespace KIWI.Services
{
    public class SaasManagementService : ISaasManagementService
    {
        private readonly IDbHelper _dbHelper;

        public SaasManagementService(IDbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public DataTable GetPlans(bool includeInactive) => _dbHelper.ExecuteDataTable("SP_Saas_GetPlans", new[]
        {
            new SqlParameter("@IncludeInactive", SqlDbType.Bit) { Value = includeInactive }
        });

        public int SavePlan(PlanModel model) => Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Saas_SavePlan", new[]
        {
            new SqlParameter("@Id", SqlDbType.Int) { Value = model.Id },
            new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = model.Name.Trim() },
            new SqlParameter("@NumberOfUsers", SqlDbType.Int) { Value = model.NumberOfUsers },
            new SqlParameter("@Amount", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = model.Amount },
            new SqlParameter("@Discount", SqlDbType.Decimal) { Precision = 5, Scale = 2, Value = model.Discount },
            new SqlParameter("@Description", SqlDbType.NVarChar, 1000) { Value = model.Description ?? string.Empty },
            new SqlParameter("@IsActive", SqlDbType.Bit) { Value = model.IsActive }
        }) ?? 0);

        public int SetPlanActive(int planId, bool isActive) => Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Saas_SetPlanActive", new[]
        {
            new SqlParameter("@Id", SqlDbType.Int) { Value = planId },
            new SqlParameter("@IsActive", SqlDbType.Bit) { Value = isActive }
        }) ?? 0);

        public DataTable GetCompanies() => _dbHelper.ExecuteDataTable("SP_Saas_GetCompanies");

        public CompanyModel? GetCompany(int companyId)
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_Saas_GetCompanyById", new[]
            {
                new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId }
            });
            if (data.Rows.Count == 0) return null;
            DataRow row = data.Rows[0];
            return new CompanyModel
            {
                Id = Convert.ToInt32(row["Id"]),
                CompanyName = Convert.ToString(row["CompanyName"]) ?? string.Empty,
                Address = Convert.ToString(row["Address"]) ?? string.Empty,
                LogoPath = Convert.ToString(row["Logopath"]) ?? string.Empty,
                GstNumber = Convert.ToString(row["GstNumber"]) ?? string.Empty,
                Pincode = Convert.ToString(row["Pincode"]) ?? string.Empty,
                MobileNumber = Convert.ToString(row["MobileNumber"]) ?? string.Empty,
                Mail = Convert.ToString(row["Mail"]) ?? string.Empty,
                DbName = Convert.ToString(row["DbName"]) ?? string.Empty,
                PlanId = Convert.ToInt32(row["PlanId"])
            };
        }

        public int UpdateCompany(CompanyModel model) => Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Saas_UpdateCompany", new[]
        {
            new SqlParameter("@Id", SqlDbType.Int) { Value = model.Id },
            new SqlParameter("@CompanyName", SqlDbType.NVarChar, 200) { Value = model.CompanyName.Trim() },
            new SqlParameter("@Address", SqlDbType.NVarChar, 500) { Value = model.Address ?? string.Empty },
            new SqlParameter("@LogoPath", SqlDbType.NVarChar, 500) { Value = model.LogoPath ?? string.Empty },
            new SqlParameter("@GstNumber", SqlDbType.NVarChar, 50) { Value = model.GstNumber ?? string.Empty },
            new SqlParameter("@Pincode", SqlDbType.NVarChar, 20) { Value = model.Pincode ?? string.Empty },
            new SqlParameter("@MobileNumber", SqlDbType.NVarChar, 30) { Value = model.MobileNumber ?? string.Empty },
            new SqlParameter("@Mail", SqlDbType.NVarChar, 254) { Value = model.Mail ?? string.Empty },
            new SqlParameter("@DbName", SqlDbType.NVarChar, 128) { Value = model.DbName.Trim() },
            new SqlParameter("@PlanId", SqlDbType.Int) { Value = model.PlanId }
        }) ?? 0);

        public int CreateCompany(CompanyModel model) => Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Saas_CreateCompany", new[]
        {
            new SqlParameter("@CompanyName", SqlDbType.NVarChar, 200) { Value = model.CompanyName.Trim() },
            new SqlParameter("@Address", SqlDbType.NVarChar, 500) { Value = model.Address ?? string.Empty },
            new SqlParameter("@LogoPath", SqlDbType.NVarChar, 500) { Value = model.LogoPath ?? string.Empty },
            new SqlParameter("@GstNumber", SqlDbType.NVarChar, 50) { Value = model.GstNumber ?? string.Empty },
            new SqlParameter("@Pincode", SqlDbType.NVarChar, 20) { Value = model.Pincode ?? string.Empty },
            new SqlParameter("@MobileNumber", SqlDbType.NVarChar, 30) { Value = model.MobileNumber ?? string.Empty },
            new SqlParameter("@Mail", SqlDbType.NVarChar, 254) { Value = model.Mail ?? string.Empty },
            new SqlParameter("@DbName", SqlDbType.NVarChar, 128) { Value = model.DbName.Trim() },
            new SqlParameter("@PlanId", SqlDbType.Int) { Value = model.PlanId }
        }) ?? 0);

        public DataTable GetAdmins() => _dbHelper.ExecuteDataTable("SP_Saas_GetAdmins");

        public TenantAdminEditModel? GetAdmin(int userId)
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_Saas_GetAdminById", new[]
            {
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId }
            });
            if (data.Rows.Count == 0) return null;
            DataRow row = data.Rows[0];
            return new TenantAdminEditModel
            {
                UserId = Convert.ToInt32(row["UserId"]),
                Username = Convert.ToString(row["Username"]) ?? string.Empty,
                Email = Convert.ToString(row["Email"]) ?? string.Empty,
                Address = Convert.ToString(row["Address"]) ?? string.Empty,
                Pincode = Convert.ToString(row["Pincode"]) ?? string.Empty,
                Mobile = Convert.ToString(row["Mobile"]) ?? string.Empty
            };
        }

        public int CreateAdmin(TenantAdminModel model)
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
            try
            {
                return Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Saas_CreateAdmin", new[]
                {
                    new SqlParameter("@CompanyId", SqlDbType.Int) { Value = model.CompanyId },
                    new SqlParameter("@Username", SqlDbType.NVarChar, 100) { Value = model.Username.Trim() },
                    new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = passwordHash },
                    new SqlParameter("@Email", SqlDbType.NVarChar, 254) { Value = model.Email.Trim() },
                    new SqlParameter("@Address", SqlDbType.NVarChar, 500) { Value = model.Address ?? string.Empty },
                    new SqlParameter("@Pincode", SqlDbType.NVarChar, 20) { Value = model.Pincode ?? string.Empty },
                    new SqlParameter("@Mobile", SqlDbType.NVarChar, 30) { Value = model.Mobile ?? string.Empty }
                }) ?? 0);
            }
            catch (SqlException ex) when (ex.Number == 51005)
            {
                return 0;
            }
        }

        public int UpdateAdmin(TenantAdminEditModel model)
        {
            string? passwordHash = string.IsNullOrWhiteSpace(model.Password)
                ? null
                : BCrypt.Net.BCrypt.HashPassword(model.Password);
            return Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Saas_UpdateAdmin", new[]
            {
                new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId },
                new SqlParameter("@Username", SqlDbType.NVarChar, 100) { Value = model.Username.Trim() },
                new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = (object?)passwordHash ?? DBNull.Value },
                new SqlParameter("@Email", SqlDbType.NVarChar, 254) { Value = model.Email.Trim() },
                new SqlParameter("@Address", SqlDbType.NVarChar, 500) { Value = model.Address ?? string.Empty },
                new SqlParameter("@Pincode", SqlDbType.NVarChar, 20) { Value = model.Pincode ?? string.Empty },
                new SqlParameter("@Mobile", SqlDbType.NVarChar, 30) { Value = model.Mobile ?? string.Empty }
            }) ?? 0);
        }

        public DataTable GetBranches(int companyId) => _dbHelper.ExecuteDataTable("SP_Saas_GetBranches", new[]
        {
            new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId }
        });

        public int CreateBranch(int companyId, int userId, string name, string code, string address) => Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Saas_CreateBranch", new[]
        {
            new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId },
            new SqlParameter("@UserId", SqlDbType.Int) { Value = userId },
            new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = name.Trim() },
            new SqlParameter("@Code", SqlDbType.NVarChar, 30) { Value = code.Trim() },
            new SqlParameter("@Address", SqlDbType.NVarChar, 500) { Value = address ?? string.Empty }
        }) ?? 0);

        public int UpdateBranch(int companyId, TenantBranchModel model) => Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Saas_UpdateBranch", new[]
        {
            new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId },
            new SqlParameter("@BranchId", SqlDbType.Int) { Value = model.Id },
            new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = model.Name.Trim() },
            new SqlParameter("@Code", SqlDbType.NVarChar, 30) { Value = model.Code.Trim() },
            new SqlParameter("@Address", SqlDbType.NVarChar, 500) { Value = model.Address ?? string.Empty }
        }) ?? 0);

        public DataTable GetUsers(int companyId) => _dbHelper.ExecuteDataTable("SP_Saas_GetUsers", new[]
        {
            new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId }
        });

        public TenantUserEditModel? GetUser(int companyId, int userId)
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_Saas_GetTenantUser", new[]
            {
                new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId },
                new SqlParameter("@UserId", SqlDbType.Int) { Value = userId }
            });
            if (data.Rows.Count == 0) return null;
            DataRow row = data.Rows[0];
            return new TenantUserEditModel
            {
                UserId = Convert.ToInt32(row["UserId"]),
                Username = Convert.ToString(row["Username"]) ?? string.Empty,
                Email = Convert.ToString(row["Email"]) ?? string.Empty,
                Address = Convert.ToString(row["Address"]) ?? string.Empty,
                Pincode = Convert.ToString(row["Pincode"]) ?? string.Empty,
                Mobile = Convert.ToString(row["Mobile"]) ?? string.Empty,
                AlternateMobile = Convert.ToString(row["AlternateMobile"]) ?? string.Empty,
                Adhar = Convert.ToString(row["Adhar"]) ?? string.Empty,
                BranchId = Convert.ToInt32(row["BranchId"])
            };
        }

        public int UpdateUser(int companyId, TenantUserEditModel model)
        {
            string? passwordHash = string.IsNullOrWhiteSpace(model.Password)
                ? null
                : BCrypt.Net.BCrypt.HashPassword(model.Password);
            return Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Saas_UpdateTenantUser", new[]
            {
                new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId },
                new SqlParameter("@UserId", SqlDbType.Int) { Value = model.UserId },
                new SqlParameter("@BranchId", SqlDbType.Int) { Value = model.BranchId },
                new SqlParameter("@Username", SqlDbType.NVarChar, 100) { Value = model.Username.Trim() },
                new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = (object?)passwordHash ?? DBNull.Value },
                new SqlParameter("@Email", SqlDbType.NVarChar, 254) { Value = model.Email.Trim() },
                new SqlParameter("@Address", SqlDbType.NVarChar, 500) { Value = model.Address ?? string.Empty },
                new SqlParameter("@Pincode", SqlDbType.NVarChar, 20) { Value = model.Pincode ?? string.Empty },
                new SqlParameter("@Mobile", SqlDbType.NVarChar, 30) { Value = model.Mobile.Trim() },
                new SqlParameter("@AlternateMobile", SqlDbType.NVarChar, 30) { Value = model.AlternateMobile ?? string.Empty },
                new SqlParameter("@Adhar", SqlDbType.NVarChar, 30) { Value = model.Adhar }
            }) ?? 0);
        }

        public int GetCompanyUserLimit(int companyId)
        {
            object? result = _dbHelper.ExecuteScalar("SP_Saas_GetCompanyUserLimit", new[]
            {
                new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId }
            });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public int CreateUser(TenantUserModel model)  
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
            object? result = _dbHelper.ExecuteScalar("SP_Saas_CreateUser", new[]
            {
                new SqlParameter("@CompanyId", SqlDbType.Int) { Value = model.CompanyId },
                new SqlParameter("@BranchId", SqlDbType.Int) { Value = model.BranchId },
                new SqlParameter("@Username", SqlDbType.NVarChar, 100) { Value = model.Username.Trim() },
                new SqlParameter("@PasswordHash", SqlDbType.NVarChar, 255) { Value = passwordHash },
                new SqlParameter("@Email", SqlDbType.NVarChar, 254) { Value = model.Email.Trim() },
                new SqlParameter("@Address", SqlDbType.NVarChar, 500) { Value = model.Address ?? string.Empty },
                new SqlParameter("@Pincode", SqlDbType.NVarChar, 20) { Value = model.Pincode ?? string.Empty },
                new SqlParameter("@Mobile", SqlDbType.NVarChar, 30) { Value = model.Mobile ?? string.Empty },
                new SqlParameter("@AlternateMobile", SqlDbType.NVarChar, 30) { Value = model.AlternateMobile ?? string.Empty },
                new SqlParameter("@Adhar", SqlDbType.NVarChar, 30) { Value = model.Adhar }
            });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public List<SalesInvoiceTemplateOption> GetSalesInvoiceTemplates()
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_Saas_GetSalesInvoiceTemplates");
            return data.Rows.Cast<DataRow>().Select(row => new SalesInvoiceTemplateOption
            {
                Id = Convert.ToInt32(row["Id"]),
                TemplateName = Convert.ToString(row["TemplateName"]) ?? string.Empty
            }).ToList();
        }

        public SalesInvoiceTemplateSettingsModel GetCompanySalesInvoiceTemplateSettings(int companyId)
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_Saas_GetCompanySalesInvoiceTemplateSettings", new[]
            {
                new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId }
            });
            if (data.Rows.Count == 0)
                throw new InvalidOperationException($"Company {companyId} was not found when loading invoice template settings.");

            DataRow row = data.Rows[0];
            return new SalesInvoiceTemplateSettingsModel
            {
                SelectedTemplateId = Convert.ToInt32(row["SalesInvoiceTemplateId"]),
                IncludeServiceCharges = Convert.ToBoolean(row["IncludeServiceCharges"]),
                IncludeOtherServiceCharges = Convert.ToBoolean(row["IncludeOtherServiceCharges"]),
                IncludeDiscount = Convert.ToBoolean(row["IncludeDiscount"]),
                Templates = GetSalesInvoiceTemplates()
            };
        }

        public int SaveCompanySalesInvoiceTemplate(int companyId, int adminUserId, SalesInvoiceTemplateSettingsModel model)
        {
            object? result = _dbHelper.ExecuteScalar("SP_Saas_SaveCompanySalesInvoiceTemplate", new[]
            {
                new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId },
                new SqlParameter("@AdminUserId", SqlDbType.Int) { Value = adminUserId },
                new SqlParameter("@TemplateId", SqlDbType.Int) { Value = model.SelectedTemplateId },
                new SqlParameter("@IncludeServiceCharges", SqlDbType.Bit) { Value = model.IncludeServiceCharges },
                new SqlParameter("@IncludeOtherServiceCharges", SqlDbType.Bit) { Value = model.IncludeOtherServiceCharges },
                new SqlParameter("@IncludeDiscount", SqlDbType.Bit) { Value = model.IncludeDiscount }
            });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public SalesInvoicePrintModel? GetSalesInvoicePrint(int companyId, long invoiceId)
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_Saas_GetSalesInvoicePrint", new[]
            {
                new SqlParameter("@CompanyId", SqlDbType.Int) { Value = companyId },
                new SqlParameter("@InvoiceId", SqlDbType.BigInt) { Value = invoiceId }
            });
            if (data.Rows.Count == 0) return null;

            DataRow first = data.Rows[0];
            var model = new SalesInvoicePrintModel
            {
                TemplateName = Convert.ToString(first["TemplateName"]) ?? string.Empty,
                CompanyName = Convert.ToString(first["CompanyName"]) ?? string.Empty,
                LogoPath = Convert.ToString(first["LogoPath"]) ?? string.Empty,
                BranchAddress = Convert.ToString(first["BranchAddress"]) ?? string.Empty,
                CustomerName = Convert.ToString(first["CustomerName"]) ?? string.Empty,
                CustomerAddress = Convert.ToString(first["CustomerAddress"]) ?? string.Empty,
                InvoiceNumber = Convert.ToString(first["InvoiceNumber"]) ?? string.Empty,
                InvoiceDate = first["InvoiceDate"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(first["InvoiceDate"]),
                TotalServiceCharge = first["TotalServiceCharge"] == DBNull.Value ? 0m : Convert.ToDecimal(first["TotalServiceCharge"]),
                TotalOtherServiceCharge = first["TotalOtherServiceCharge"] == DBNull.Value ? 0m : Convert.ToDecimal(first["TotalOtherServiceCharge"]),
                TotalDiscount = first["TotalDiscount"] == DBNull.Value ? 0m : Convert.ToDecimal(first["TotalDiscount"]),
                IncludeServiceCharges = first["IncludeServiceCharges"] != DBNull.Value && Convert.ToBoolean(first["IncludeServiceCharges"]),
                IncludeOtherServiceCharges = first["IncludeOtherServiceCharges"] != DBNull.Value && Convert.ToBoolean(first["IncludeOtherServiceCharges"]),
                IncludeDiscount = first["IncludeDiscount"] != DBNull.Value && Convert.ToBoolean(first["IncludeDiscount"]),
                Subtotal = first["Subtotal"] == DBNull.Value ? 0m : Convert.ToDecimal(first["Subtotal"]),
                Total = first["Total"] == DBNull.Value ? 0m : Convert.ToDecimal(first["Total"])
            };

            foreach (DataRow row in data.Rows)
            {
                model.Lines.Add(new SalesInvoicePrintLine
                {
                    Description = Convert.ToString(row["Description"]) ?? string.Empty,
                    Details = Convert.ToString(row["Details"]) ?? string.Empty,
                    Quantity = Convert.ToDecimal(row["Quantity"]),
                    Rate = Convert.ToDecimal(row["Rate"]),
                    Amount = Convert.ToDecimal(row["Amount"])
                });
            }
            return model;
        }
    }
}
