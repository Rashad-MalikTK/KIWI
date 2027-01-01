using BCrypt.Net;
using KIWI.Models.IpModels;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Net;
using System.Security.Cryptography;
using System.Xml.Linq;
using static KIWI.Models.IpModels.Common;
namespace KIWI.Services
{
    public class ItemGroupService : IItemGroupService
    {
        private readonly IDbHelper _dbHelper;

        public ItemGroupService(IDbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        #region User

        public int InsertUser(Ip_Register model)
        {
            var newUserId = new SqlParameter("@new_user_id", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);
            SqlParameter[] parameters =
            {
                new SqlParameter("@user_name",      model.Username),
                new SqlParameter("@password",       passwordHash),
                new SqlParameter("@email",          model.Email),
                new SqlParameter("@address",        model.Address),
                new SqlParameter("@pincode",        model.Pincode),
                new SqlParameter("@mobile",         model.Mobile),
                new SqlParameter("@alt_mobile",     model.AlternateMobile == null ? "":model.AlternateMobile),
                new SqlParameter("@aadhar_number",  model.Adhar),
                new SqlParameter("@created_date",   DateTime.Now),
                new SqlParameter("@branch_id",  model.BranchId),
                newUserId
            };

            _dbHelper.ExecuteScalar("usp_InsertUser", parameters);
            return newUserId.Value == DBNull.Value ? 0 : Convert.ToInt32(newUserId.Value);
        }

        public (int UserId, string PasswordHash) ValidateUser(string username)
        {
            var userId = new SqlParameter("@user_id", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };
            var password = new SqlParameter("@password", SqlDbType.NVarChar, 255)
            {
                Direction = ParameterDirection.Output
            };

            SqlParameter[] parameters =
            {
                new SqlParameter("@user_name", username),
                userId,
                password
            };

            _dbHelper.ExecuteScalar("SP_ValidateUser", parameters);

            int id = userId.Value == DBNull.Value ? 0 : Convert.ToInt32(userId.Value);
            string hash = password.Value == DBNull.Value ? null : password.Value.ToString();

            return (id, hash);
        }
        public UserSession GetUserById(int userId)
        {
            SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };

            DataTable dt = _dbHelper.ExecuteDataTable("SP_Saas_GetUserById", parameters);
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            return new UserSession
            {
                UserId = Convert.ToInt32(r["user_id"]),
                Username = Convert.ToString(r["user_name"]) ?? string.Empty,
                Email = Convert.ToString(r["user_email"]) ?? string.Empty,
                Mobile = r["user_mobile"] == DBNull.Value ? 0 : Convert.ToInt64(r["user_mobile"]),
                BranchId = r["user_branch_id"] == DBNull.Value ? 0 : Convert.ToInt32(r["user_branch_id"]),
                CompanyId = r["CompanyId"] == DBNull.Value ? 0 : Convert.ToInt32(r["CompanyId"]),
                IsAdmin = Convert.ToBoolean(r["IsAdmin"]),
                IsSuperAdmin = Convert.ToBoolean(r["IsSuperAdmin"])
            };
        }

        public List<Ip_UserCredentialUser> GetCredentialUsers()
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_GetCredentialUsers");
            List<Ip_UserCredentialUser> users = new List<Ip_UserCredentialUser>();

            if (data == null)
                return users;

            foreach (DataRow row in data.Rows)
            {
                users.Add(new Ip_UserCredentialUser
                {
                    UserId = row["user_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["user_id"]),
                    Username = Convert.ToString(row["username"]) ?? string.Empty,
                    BranchName = Convert.ToString(row["branch_name"]) ?? string.Empty,
                    Address = Convert.ToString(row["address"]) ?? string.Empty
                });
            }

            return users;
        }

        public List<Ip_CredentialCategory> GetCredentialCategories()
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_GetCredentialCategories");
            List<Ip_CredentialCategory> categories = new List<Ip_CredentialCategory>();

            if (data == null)
                return categories;

            foreach (DataRow row in data.Rows)
            {
                categories.Add(new Ip_CredentialCategory
                {
                    Category = Convert.ToString(row["category"]) ?? string.Empty
                });
            }

            return categories;
        }

        public List<Ip_CredentialFunction> GetCredentialFunctions(string category)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@category", category ?? string.Empty)
            };
            DataTable data = _dbHelper.ExecuteDataTable("SP_GetCredentialFunctions", parameters);
            List<Ip_CredentialFunction> functions = new List<Ip_CredentialFunction>();

            if (data == null)
                return functions;

            foreach (DataRow row in data.Rows)
            {
                functions.Add(new Ip_CredentialFunction
                {
                    Id = row["id"] == DBNull.Value ? 0 : Convert.ToInt32(row["id"]),
                    FunctionName = Convert.ToString(row["function_name"]) ?? string.Empty,
                    Category = Convert.ToString(row["category"]) ?? string.Empty,
                    Head = Convert.ToString(row["head"]) ?? string.Empty
                });
            }

            return functions;
        }

        public List<int> GetUserCredentialIds(int userId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@user_id", userId)
            };
            DataTable data = _dbHelper.ExecuteDataTable("SP_GetUserCredentials", parameters);
            List<int> ids = new List<int>();

            if (data == null || data.Rows.Count == 0)
                return ids;

            string value = Convert.ToString(data.Rows[0]["credential_form_ids"]) ?? string.Empty;
            foreach (string item in value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (int.TryParse(item, out int id))
                    ids.Add(id);
            }

            return ids.Distinct().ToList();
        }

        public bool SaveUserCredentials(int userId, string credentialFormIds)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@user_id", userId),
                new SqlParameter("@credential_form_ids", credentialFormIds ?? string.Empty)
            };

            object? result = _dbHelper.ExecuteScalar("SP_SaveUserCredentials", parameters);
            bool isSuccess = result != null && result != DBNull.Value && Convert.ToBoolean(result);
            return isSuccess;
        }
        public List<Ip_UserPermission> GetUserPermissions(int userId)
        {
            SqlParameter[] parameters = { new SqlParameter("@user_id", userId) };
            DataTable data = _dbHelper.ExecuteDataTable("SP_GetUserPermissionDetails", parameters);
            List<Ip_UserPermission> permissions = new List<Ip_UserPermission>();

            if (data == null)
                return permissions;

            foreach (DataRow row in data.Rows)
            {
                permissions.Add(new Ip_UserPermission
                {
                    FunctionName = Convert.ToString(row["function_name"]) ?? string.Empty,
                    Checked = row["checked"] != DBNull.Value && Convert.ToBoolean(row["checked"])
                });
            }

            return permissions;
        }
        #endregion

        #region Branch
        public int CreateBranch(Ip_Branch model)
        {
            SqlParameter[] parameters =
            {
        new SqlParameter("@name", (object?)model.Name ?? DBNull.Value),
        new SqlParameter("@code", (object?)model.Code ?? DBNull.Value),
        new SqlParameter("@address", (object?)model.Address ?? DBNull.Value),
        new SqlParameter("@gst_number", (object?)model.GstNumber ?? DBNull.Value),
        new SqlParameter("@email", (object?)model.Email ?? DBNull.Value),
        new SqlParameter("@user_id", model.UserId),
        new SqlParameter("@company_id", model.CompanyId),
    };
            object? result = _dbHelper.ExecuteScalar("SP_InsertBranch", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public int UpdateBranch(Ip_Branch model)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", model.Id),
                new SqlParameter("@name", model.Name),
                new SqlParameter("@code", model.Code),
                new SqlParameter("@address", model.Address),
                new SqlParameter("@gst_number", model.GstNumber),
                new SqlParameter("@email", model.Email),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateBranch", parameters);
            return Convert.ToInt32(result);
        }

        public int DeleteBranch(int id)
        {
            SqlParameter[] parameters =
            {
        new SqlParameter("@id", id),
    };
            object? result = _dbHelper.ExecuteScalar("SP_DeleteBranch", parameters);
            return Convert.ToInt32(result);
        }

        public DataTable GetAllBranch(int companyId)
        {
            return _dbHelper.ExecuteDataTable("sp_GetAllBranch", new[]
            {
                new SqlParameter("@company_id", companyId)
            });
        }

        public Ip_Branch GetBranchById(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", id),
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetBranchById", parameters);
            Ip_Branch obj = new Ip_Branch();
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                obj.Id = Convert.ToInt32(row["id"]);
                obj.Name = row["name"].ToString();
                obj.Code = row["code"].ToString();
                obj.Address = row["address"].ToString();
                obj.GstNumber = row["gst_number"].ToString();
                obj.Email = row["email"].ToString();
            }
            return obj;
        }
        #endregion

        #region ItemGroup
        public DataTable GetAll(int companyId, int branchId)
        {
            return _dbHelper.ExecuteDataTable("SP_GetAllItemGroup", new[]
            {
                new SqlParameter("@CompanyId", companyId),
                new SqlParameter("@BranchId", branchId)
            });
        }
        public DataTable GetAllStockItem(int branchId, int companyId)
        {
            return _dbHelper.ExecuteDataTable("SP_StockItem_GetAll", new[]
            {
                new SqlParameter("@BranchId", branchId),
                new SqlParameter("@CompanyId", companyId)
            });
        }

        public DataTable GetById(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id)
            };
            return _dbHelper.ExecuteDataTable("SP_ItemGroup_GetById", parameters);
        }

        public int Create(Ip_ItemGroup model)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Name", model.Name ?? ""),
                new SqlParameter("@Code", model.Code ?? ""),
                new SqlParameter("@UserId", model.UserId),
                new SqlParameter("@CreatedDate", model.CreatedDate),
                new SqlParameter("@BranchId", model.BranchId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_ItemGroup_Create", parameters);
            return Convert.ToInt32(result);
        }
        public int CreateStock(Ip_ItemStock model)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Name", model.StockItemName ?? ""),
                new SqlParameter("@Code", model.StockItemCode ?? ""),
                new SqlParameter("@ItemGroupId", model.ItemGroupId),
                new SqlParameter("@UserId", model.UserId),
                new SqlParameter("@CreatedDate", model.CreatedDate),
                new SqlParameter("@IsActive", model.IsActive)
            };
            object? result = _dbHelper.ExecuteScalar("SP_StockItem_Create", parameters);
            return Convert.ToInt32(result);
        }

        public Ip_ItemStock GetStockItemById(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id)
            };

            DataTable data = _dbHelper.ExecuteDataTable("SP_StockItem_GetById", parameters);
            if (data.Rows.Count == 0)
                return null;

            DataRow row = data.Rows[0];
            return new Ip_ItemStock
            {
                Id = Convert.ToInt32(row["id"]),
                StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                StockItemCode = Convert.ToString(row["stock_item_code"]) ?? string.Empty,
                ItemGroupId = row["item_group_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["item_group_id"]),
                DesignstyleId = row["designstyle_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["designstyle_id"]),
                CreatedDate = row["created_date"] == DBNull.Value ? null : Convert.ToDateTime(row["created_date"]),
                UserId = row["user_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["user_id"]),
                IsActive = row["is_active"] != DBNull.Value && Convert.ToBoolean(row["is_active"])
            };
        }

        public int UpdateStock(Ip_ItemStock model)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", model.Id),
                new SqlParameter("@Name", model.StockItemName ?? string.Empty),
                new SqlParameter("@Code", model.StockItemCode ?? string.Empty),
                new SqlParameter("@ItemGroupId", model.ItemGroupId),
                new SqlParameter("@DesignstyleId", model.DesignstyleId),
                new SqlParameter("@UserId", model.UserId),
                new SqlParameter("@RowDate", DateTime.Now),
                new SqlParameter("@IsActive", model.IsActive)
            };

            object? result = _dbHelper.ExecuteScalar("SP_StockItem_Update", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public int Update(Ip_ItemGroup model)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", model.Id),
                new SqlParameter("@Name", model.Name ?? ""),
                new SqlParameter("@Code", model.Code ?? "")
            };
            return _dbHelper.ExecuteNonQuery("SP_ItemGroup_Update", parameters);
        }

        public int Delete(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id)
            };

            return _dbHelper.ExecuteNonQuery("SP_ItemGroup_Delete", parameters);
        }

        #endregion

        #region Inventory attributes
        public DataTable GetAllColors(int branchId, int companyId) => _dbHelper.ExecuteDataTable("SP_GetAllColor", new[]
        {
            new SqlParameter("@BranchId", branchId),
            new SqlParameter("@CompanyId", companyId)
        });

        public int CreateColor(Ip_Color model)
        {
            return Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Color_Create", new SqlParameter[]
            {
                new("@Name", model.Name), new("@Code", model.Code),
                new("@UserId", model.UserId), new("@CreatedDate", model.CreatedDate)
            }));
        }

        public Ip_Color GetColorById(int id) => MapColor(_dbHelper.ExecuteDataTable("SP_Color_GetById", new[] { new SqlParameter("@Id", id) }));

        public int UpdateColor(Ip_Color model)
        {
            return Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Color_Update", new SqlParameter[]
            {
                new("@Id", model.Id), new("@Name", model.Name), new("@Code", model.Code)
            }));
        }

        public int DeleteColor(int id) => Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Color_Delete", new[] { new SqlParameter("@Id", id) }));
        private static Ip_Color MapColor(DataTable data)
        {
            if (data.Rows.Count == 0) return null;
            var row = data.Rows[0];
            return new Ip_Color { Id = Convert.ToInt32(row["id"]), Name = row["name"].ToString() ?? "", Code = row["code"].ToString() ?? "", CreatedDate = Convert.ToDateTime(row["created_date"]), UserId = Convert.ToInt32(row["user_id"]) };
        }
        #endregion

        #region AccountGroup
        public int CreateAccountGroup(Ip_AccountGroup model)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Name", model.Name),
                new SqlParameter("@Code", model.Code),
                new SqlParameter("@AccountNatureId", model.AccountNatureId),
                new SqlParameter("@UserId", model.UserId),
                new SqlParameter("@AccountGroupMasterId", model.AccountGroupMasterId),
                new SqlParameter("@BranchId", model.BranchId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertAccountGroup", parameters);
            return Convert.ToInt32(result);
        }

        public int UpdateAccountGroup(Ip_AccountGroup model)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", model.Id),
                new SqlParameter("@Name", model.Name),
                new SqlParameter("@Code", model.Code),
                new SqlParameter("@AccountNatureId", model.AccountNatureId),
                new SqlParameter("@AccountGroupMasterId", model.AccountGroupMasterId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateAccountGroup", parameters);
            return Convert.ToInt32(result);
        }

        public int DeleteAccountGroup(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id),
            };
            object? result = _dbHelper.ExecuteScalar("SP_DeleteAccountGroup", parameters);
            return Convert.ToInt32(result);
        }

        public DataTable GetAllAccountGroup(int branchId, int companyId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@BranchId", branchId),
                new SqlParameter("@CompanyId", companyId)
            };
            return _dbHelper.ExecuteDataTable("SP_GetAllAccountGroup", parameters);
        }

        public Ip_AccountGroup GetAccountGroupById(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id),
            };

            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetAccountGroupById", parameters);
            Ip_AccountGroup obj = new Ip_AccountGroup();
            if (dt.Rows.Count > 0)
            {
                obj.Id = Convert.ToInt32(dt.Rows[0]["id"]);
                obj.Name = dt.Rows[0]["name"].ToString();
                obj.Code = dt.Rows[0]["code"].ToString();
                obj.AccountNatureId = Convert.ToInt32(dt.Rows[0]["account_nature_id"]);
                obj.CreatedDate = Convert.ToDateTime(dt.Rows[0]["created_date"]);
                obj.AccountGroupMasterId = Convert.ToInt32(dt.Rows[0]["account_group_master_id"]);
            }
            return obj;
        }

        #endregion

        #region Vouchertype
        public int CreateVouchertype(Ip_VoucherType model)
        {
            SqlParameter[] parameters =
            {
               new SqlParameter("@Name", model.Name),
               new SqlParameter("@Code", model.Code),
               new SqlParameter("@VoucherTypeMasterId", model.VoucherTypeMasterId),
               new SqlParameter("@IsActive", model.IsActive),
               new SqlParameter("@VoucherAccountLedgerId", model.VoucherAccountLedgerId),
               new SqlParameter("@RoundOffLedgerId", model.RoundOffLedgerId),
               new SqlParameter("@UserId", model.UserId),
               new SqlParameter("@BranchId", model.BranchId),
            };

            object? result = _dbHelper.ExecuteScalar("SP_InsertVoucherType", parameters);

            return Convert.ToInt32(result);
        }
        public int UpdateVouchertype(Ip_VoucherType model)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", model.Id),
                new SqlParameter("@Name", model.Name),
                new SqlParameter("@Code", model.Code),
                new SqlParameter("@VoucherTypeMasterId", model.VoucherTypeMasterId),
                new SqlParameter("@IsActive", model.IsActive),
                new SqlParameter("@VoucherAccountLedgerId", model.VoucherAccountLedgerId),
                new SqlParameter("@RoundOffLedgerId", model.RoundOffLedgerId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateVoucherType", parameters);
            return Convert.ToInt32(result);
        }
        public int DeleteVouchertype(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id),
            };
            object? result = _dbHelper.ExecuteScalar("SP_DeleteVoucherType", parameters);
            return Convert.ToInt32(result);
        }

        public DataTable GetAllVoucherType(int branchId, int companyId, int vouchertypemasterid)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@branch_id", branchId),
                new SqlParameter("@company_id", companyId),
                new SqlParameter("@vouchertypemaster_id", vouchertypemasterid),
            };
            return _dbHelper.ExecuteDataTable("SP_GetAllVoucherType", parameters);
        }
        public SRVC_GetVoucherType_Model GetVouchertypeById(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id),
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetVoucherTypeById", parameters);
            SRVC_GetVoucherType_Model obj = new SRVC_GetVoucherType_Model();
            if (dt.Rows.Count > 0)
            {
                obj.Id = Convert.ToInt32(dt.Rows[0]["id"]);
                obj.Name = dt.Rows[0]["name"].ToString();
                obj.Code = dt.Rows[0]["code"].ToString();
                obj.VoucherTypeMasterId = Convert.ToInt32(dt.Rows[0]["voucher_type_master_id"]);
                obj.IsActive = Convert.ToBoolean(dt.Rows[0]["is_active"]);
                obj.VoucherAccountLedgerId = Convert.ToInt32(dt.Rows[0]["voucher_account_ledger_id"]);
                obj.VoucherAccountLedgerName = dt.Rows[0]["voucheraccountledgername"].ToString();
                obj.RoundOffLedgerId = Convert.ToInt32(dt.Rows[0]["round_Off_ledger_id"]);
                obj.RoundOffLedgerName = dt.Rows[0]["roundoffledgername"].ToString();
            }
            return obj;
        }

        public DataTable GetSalesAccountLedgers(int companyId, int branchId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@company_id", companyId),
                new SqlParameter("@branch_id", branchId)
            };
            return _dbHelper.ExecuteDataTable("SP_GetSalesAccountLedgers", parameters);
        }


        public DataTable GetDiscountAccountLedgers(int companyId, int branchId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@company_id", companyId),
                new SqlParameter("@branch_id", branchId)
            };
            return _dbHelper.ExecuteDataTable("SP_GetDiscountAccountLedgers", parameters);
        }

        public DataTable GetRoundOffAccountLedgers(int companyId, int branchId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@company_id", companyId),
                new SqlParameter("@branch_id", branchId)
            };
            return _dbHelper.ExecuteDataTable("SP_GetRoundOffAccountLedgers", parameters);
        }

        public Ip_VoucherType GetVoucherTypeById(int id)
        {
            SqlParameter[] parameters = { new SqlParameter("@Id", id) };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetVoucherTypeById", parameters);

            if (dt == null || dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];
            return new Ip_VoucherType
            {
                Id = Convert.ToInt32(row["id"]),
                Name = row["name"].ToString(),
                Code = row["code"].ToString(),
                VoucherTypeMasterId = Convert.ToInt32(row["voucher_type_master_id"]),
                IsActive = Convert.ToBoolean(row["is_active"]),
                VoucherAccountLedgerId = Convert.ToInt32(row["voucher_account_ledger_id"]),
                RoundOffLedgerId = Convert.ToInt32(row["round_Off_ledger_id"]),
            };
        }

        public int UpdateVoucherType(Ip_VoucherType model)
        {
            SqlParameter[] parameters =
            {
        new SqlParameter("@Id", model.Id),
        new SqlParameter("@Name", model.Name),
        new SqlParameter("@Code", model.Code),
        new SqlParameter("@VoucherTypeMasterId", model.VoucherTypeMasterId),
        new SqlParameter("@IsActive", model.IsActive),
        new SqlParameter("@VoucherAccountLedgerId", model.VoucherAccountLedgerId),
        new SqlParameter("@RoundOffLedgerId", model.RoundOffLedgerId),
    };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateVoucherType", parameters);
            return Convert.ToInt32(result);
        }

        public int DeleteVoucherType(int id)
        {
            SqlParameter[] parameters = { new SqlParameter("@Id", id) };
            object? result = _dbHelper.ExecuteScalar("SP_DeleteVoucherType", parameters);
            return Convert.ToInt32(result);
        }
        #endregion

        #region DutiesAndTaxes

        public int CreateDutiesAndTaxes(Ip_DutiesAndTaxes model)
        {
            SqlParameter[] parameters =
            {
               new SqlParameter("@name", model.Name),
               new SqlParameter("@code", model.Code),
               new SqlParameter("@output_ledger_id", model.OutputLedgerId),
               new SqlParameter("@input_ledger_id", model.InputLedgerId),
               new SqlParameter("@user_id",model.UserId),
            };

            object? result = _dbHelper.ExecuteScalar("SP_CreateDutiesAndTaxes", parameters);

            return Convert.ToInt32(result);
        }
        public int UpdateDutiesAndTaxes(Ip_DutiesAndTaxes model)
        {
            SqlParameter[] parameters =
            {
               new SqlParameter("@id", model.Id),
               new SqlParameter("@name", model.Name),
               new SqlParameter("@code", model.Code),
               new SqlParameter("@output_ledger_id", model.OutputLedgerId),
               new SqlParameter("@input_ledger_id", model.InputLedgerId),
               new SqlParameter("@user_id",model.UserId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateDutiesAndTaxes", parameters);
            return Convert.ToInt32(result);
        }
        public int DeleteDutiesAndTaxes(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", id),
            };
            object? result = _dbHelper.ExecuteScalar("SP_DeleteDutiesAndTaxes", parameters);
            return Convert.ToInt32(result);
        }

        public DataTable GetAllDutiesAndTaxes()
        {
            return _dbHelper.ExecuteDataTable("SP_GetAllDutiesAndTaxes");
        }

        public SRVC_GetDutiesAndTaxes_Model GetDutiesAndTaxesById(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", id),
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetDutiesAndTaxesById", parameters);
            SRVC_GetDutiesAndTaxes_Model obj = new SRVC_GetDutiesAndTaxes_Model();
            if (dt.Rows.Count > 0)
            {
                obj.Id = Convert.ToInt32(dt.Rows[0]["id"]);
                obj.Name = dt.Rows[0]["name"].ToString();
                obj.Code = dt.Rows[0]["code"].ToString();
                obj.OutputLedgerId = Convert.ToInt32(dt.Rows[0]["output_ledger_id"]);
                obj.InputLedgerId = Convert.ToInt32(dt.Rows[0]["input_ledger_id"]);
                obj.CreatedDate = Convert.ToDateTime(dt.Rows[0]["created_date"]);
                obj.OutputLedgerName = dt.Rows[0]["outputledgername"].ToString();
            }
            return obj;
        }
        #endregion

        #region Ledger
        public int CreateLedger(Ip_Ledger model)
        {
            SqlParameter[] parameters =
            {
               new SqlParameter("@name", model.Name),
               new SqlParameter("@code", model.Code),
               new SqlParameter("@account_group_id", model.AccountGroupId),
               new SqlParameter("@ledger_kind", model.LedgerKind),
               new SqlParameter("@phone",model.Phone),
               new SqlParameter("@email",model.Email),
               new SqlParameter("@Address",model.Address),
               new SqlParameter("@is_active",model.IsActive),
               new SqlParameter("@user_id",model.UserId),
               new SqlParameter("@branch_id",model.BranchId),
            };

            object? result = _dbHelper.ExecuteScalar("SP_CreateLedger", parameters);

            return Convert.ToInt32(result);
        }
        public int CreatePartialLedger(SRVC_PartialLedgerCreate_Model model)
        {
            SqlParameter[] parameters =
            {
               new SqlParameter("@name", model.NewLedgerName),
               new SqlParameter("@code", model.Code),
               new SqlParameter("@ledger_kind", model.LedgerKind),
               new SqlParameter("@phone",model.NewLedgerPhone),
               new SqlParameter("@user_id",model.UserId),
               new SqlParameter("@branch_id",model.BranchId),
            };

            object? LedgerId = _dbHelper.ExecuteScalar("SP_CreatePartialLedger", parameters);

            return Convert.ToInt32(LedgerId);
        }
        public int UpdateLedger(Ip_Ledger model)
        {
            SqlParameter[] parameters =
            {
               new SqlParameter("@id", model.Id),
               new SqlParameter("@name", model.Name),
               new SqlParameter("@code", model.Code),
               new SqlParameter("@account_group_id", model.AccountGroupId),
               new SqlParameter("@ledger_kind", model.LedgerKind),
               new SqlParameter("@phone",model.Phone),
               new SqlParameter("@email",model.Email),
               new SqlParameter("@Address",model.Address),
               new SqlParameter("@is_active",model.IsActive),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateLedger", parameters);
            return Convert.ToInt32(result);
        }
        public int DeleteLedger(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", id),
            };
            object? result = _dbHelper.ExecuteScalar("SP_DeleteLedger", parameters);
            return Convert.ToInt32(result);
        }

        public DataTable GetAllLedger(int branchId, int companyId, int accountgroupmasterid)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@branchId", branchId),
                new SqlParameter("@companyId", companyId),
                new SqlParameter("@accountgroupmasterid", accountgroupmasterid)
            };
            return _dbHelper.ExecuteDataTable("SP_GetAllLedger", parameters);
        }

        public List<Ip_LedgerReport> GetLedgerReport(int ledgerId, int branchId, int companyId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ledger_id", ledgerId),
                new SqlParameter("@branchId", branchId),
                new SqlParameter("@companyId", companyId)
            };

            DataTable data = _dbHelper.ExecuteDataTable("SP_GetLedgerReport", parameters);
            List<Ip_LedgerReport> report = new List<Ip_LedgerReport>();

            foreach (DataRow row in data.Rows)
            {
                report.Add(new Ip_LedgerReport
                {
                    LedgerId = Convert.ToInt32(row["ledger_id"]),
                    LedgerName = Convert.ToString(row["ledger_name"]) ?? string.Empty,
                    TotalCredit = row["total_credit"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_credit"]),
                    TotalDebit = row["total_debit"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_debit"])
                });
            }

            return report;
        }

        public List<Ip_LedgerDetailedReport> GetLedgerDetailedReport(int ledgerId, int branchId, int companyId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@ledger_id", ledgerId),
                new SqlParameter("@branchId", branchId),
                new SqlParameter("@companyId", companyId),
            };

            DataTable data = _dbHelper.ExecuteDataTable("SP_GetLedgerDetailedReport", parameters);
            List<Ip_LedgerDetailedReport> report = new List<Ip_LedgerDetailedReport>();

            foreach (DataRow row in data.Rows)
            {
                report.Add(new Ip_LedgerDetailedReport
                {
                    LedgerName = Convert.ToString(row["ledger_name"]) ?? string.Empty,
                    InvoiceNumber = Convert.ToString(row["invoice_number"]) ?? string.Empty,
                    Credit = row["credit"] == DBNull.Value ? 0 : Convert.ToDecimal(row["credit"]),
                    Debit = row["debit"] == DBNull.Value ? 0 : Convert.ToDecimal(row["debit"]),
                    TransactionDate = row["transaction_date"] == DBNull.Value
                        ? DateTime.MinValue
                        : Convert.ToDateTime(row["transaction_date"])
                });
            }

            return report;
        }

        public long CreatePayment(Ip_Payment model, int userId, int branchId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@invoice_number", model.InvoiceNumber),
                new SqlParameter("@payment_mode", model.PaymentMode),
                new SqlParameter("@payment_date", model.PaymentDate),
                new SqlParameter("@from_ledger_id", model.CashLedgerId),
                new SqlParameter("@to_ledger_id", model.ToLedgerId),
                new SqlParameter("@amount", model.Amount),
                new SqlParameter("@description", model.Description ?? string.Empty),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@branch_id", branchId)
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertPayment", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public DataTable GetAllPayments(IP_PurchaseInvoiceFilterModel model)
        {
            var invoiceNo = string.IsNullOrWhiteSpace(model.InvoiceNo) ? null : model.InvoiceNo.Trim();

            var parameters = new[]
            {
                new SqlParameter("@FromDate",  SqlDbType.Date)         { Value = model.FromDate.Date },
                new SqlParameter("@ToDate",    SqlDbType.Date)         { Value = model.ToDate.Date },
                new SqlParameter("@BranchId",  SqlDbType.Int)          { Value = model.BranchId },
                new SqlParameter("@IsAdmin",   SqlDbType.Int)          { Value = model.IsAdmin },
                new SqlParameter("@CompanyId", SqlDbType.Int)          { Value = model.CompanyId },
                new SqlParameter("@InvoiceNo", SqlDbType.NVarChar, 50) { Value = (object?)invoiceNo ?? DBNull.Value }
            };
            return _dbHelper.ExecuteDataTable("SP_GetAllPayment", parameters);
        }

        public Ip_Payment GetPaymentById(long id)
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_GetPaymentById", new[] { new SqlParameter("@id", id) });
            if (data.Rows.Count == 0)
                return null;

            DataRow row = data.Rows[0];
            return new Ip_Payment
            {
                Id = Convert.ToInt64(row["id"]),
                InvoiceNumber = Convert.ToString(row["invoice_number"]) ?? string.Empty,
                PaymentMode = Convert.ToString(row["payment_mode"]) ?? "Cash",
                PaymentDate = Convert.ToDateTime(row["payment_date"]),
                CashLedgerId = Convert.ToInt32(row["from_ledger_id"]),
                ToLedgerId = Convert.ToInt32(row["to_ledger_id"]),
                Amount = Convert.ToDecimal(row["amount"]),
                Description = Convert.ToString(row["description"]) ?? string.Empty
            };
        }

        public bool UpdatePayment(Ip_Payment model, int userId, int branchId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", model.Id),
                new SqlParameter("@payment_mode", model.PaymentMode),
                new SqlParameter("@payment_date", model.PaymentDate),
                new SqlParameter("@from_ledger_id", model.CashLedgerId),
                new SqlParameter("@to_ledger_id", model.ToLedgerId),
                new SqlParameter("@amount", model.Amount),
                new SqlParameter("@description", model.Description ?? string.Empty),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@branch_id", branchId)
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdatePayment", parameters);
            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        public long CreateReceipt(Ip_Receipt model, int userId, int branchId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@invoice_number", model.InvoiceNumber),
                new SqlParameter("@reciept_mode", model.ReceiptMode),
                new SqlParameter("@reciept_date", model.ReceiptDate),
                new SqlParameter("@from_ledger_id", model.CashLedgerId),
                new SqlParameter("@to_ledger_id", model.ToLedgerId),
                new SqlParameter("@amount", model.Amount),
                new SqlParameter("@description", model.Description ?? string.Empty),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@branch_id", branchId)
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertReciept", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public DataTable GetAllReceipts(IP_PurchaseInvoiceFilterModel model)
        {
            var invoiceNo = string.IsNullOrWhiteSpace(model.InvoiceNo) ? null : model.InvoiceNo.Trim();

            var parameters = new[]
            {
                new SqlParameter("@FromDate",  SqlDbType.Date)         { Value = model.FromDate.Date },
                new SqlParameter("@ToDate",    SqlDbType.Date)         { Value = model.ToDate.Date },
                new SqlParameter("@BranchId",  SqlDbType.Int)          { Value = model.BranchId },
                new SqlParameter("@IsAdmin",   SqlDbType.Int)          { Value = model.IsAdmin },
                new SqlParameter("@CompanyId", SqlDbType.Int)          { Value = model.CompanyId },
                new SqlParameter("@InvoiceNo", SqlDbType.NVarChar, 50) { Value = (object?)invoiceNo ?? DBNull.Value }
            };
            return _dbHelper.ExecuteDataTable("SP_GetAllReciept", parameters);
        }

        public Ip_Receipt GetReceiptById(long id)
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_GetRecieptById", new[] { new SqlParameter("@id", id) });
            if (data.Rows.Count == 0)
                return null;

            DataRow row = data.Rows[0];
            return new Ip_Receipt
            {
                Id = Convert.ToInt64(row["id"]),
                InvoiceNumber = Convert.ToString(row["invoice_number"]) ?? string.Empty,
                ReceiptMode = Convert.ToString(row["Reciept_mode"]) ?? "Cash",
                ReceiptDate = Convert.ToDateTime(row["Reciept_date"]),
                CashLedgerId = Convert.ToInt32(row["from_ledger_id"]),
                ToLedgerId = Convert.ToInt32(row["to_ledger_id"]),
                Amount = Convert.ToDecimal(row["amount"]),
                Description = Convert.ToString(row["description"]) ?? string.Empty
            };
        }

        public bool UpdateReceipt(Ip_Receipt model, int userId, int branchId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", model.Id),
                new SqlParameter("@reciept_mode", model.ReceiptMode),
                new SqlParameter("@reciept_date", model.ReceiptDate),
                new SqlParameter("@from_ledger_id", model.CashLedgerId),
                new SqlParameter("@to_ledger_id", model.ToLedgerId),
                new SqlParameter("@amount", model.Amount),
                new SqlParameter("@description", model.Description ?? string.Empty),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@branch_id", branchId)
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateReciept", parameters);
            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        public SRVC_getLedgerById_Model GetLedgerById(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", id),
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetLedgerById", parameters);
            SRVC_getLedgerById_Model obj = new SRVC_getLedgerById_Model();
            if (dt.Rows.Count > 0)
            {
                obj.Id = Convert.ToInt32(dt.Rows[0]["id"]);
                obj.Name = dt.Rows[0]["name"].ToString();
                obj.Code = dt.Rows[0]["code"].ToString();
                obj.AccountGroupId = Convert.ToInt32(dt.Rows[0]["account_group_id"]);
                obj.AccountGroupName = dt.Rows[0]["accountgroupname"].ToString();
                obj.LedgerKind = dt.Rows[0]["ledger_kind"].ToString();
                obj.Phone = dt.Rows[0]["phone"].ToString();
                obj.Email = dt.Rows[0]["email"].ToString();
                obj.Address = dt.Rows[0]["Address"].ToString();
                obj.IsActive = Convert.ToBoolean(dt.Rows[0]["is_active"]);
            }
            return obj;
        }
        public string GenerateLedgerCode()
        {
            int length = 6;
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var code = new char[length];
            for (int i = 0; i < length; i++)
                code[i] = chars[RandomNumberGenerator.GetInt32(chars.Length)];

            return new string(code);
        }
        #endregion

        #region damage invoice
        public DataTable GetAllDamageInvoices(Ip_DamageInvoiceFilterModel model)
        {
            return _dbHelper.ExecuteDataTable("SP_Damage_GetAll", new[]
            {
                new SqlParameter("@FromDate", model.FromDate),
                new SqlParameter("@ToDate", model.ToDate),
                new SqlParameter("@BranchId", model.BranchId),
                new SqlParameter("@IsAdmin", model.IsAdmin),
                new SqlParameter("@CompanyId", model.CompanyId),
                new SqlParameter("@InvoiceNo", model.InvoiceNo ?? string.Empty)
            });
        }

        public Ip_DamageInvoice GetDamageInvoiceById(long damageMasterId)
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_Damage_GetById", new[]
            {
                new SqlParameter("@DamageMasterId", damageMasterId)
            });
            if (data.Rows.Count == 0) return null;

            DataRow first = data.Rows[0];
            Ip_DamageInvoice invoice = new()
            {
                DamageMasterId = Convert.ToInt64(first["damage_master_id"]),
                VoucherMasterId = Convert.ToInt64(first["voucher_master_id"]),
                InvoiceNumber = Convert.ToString(first["invoice_number"]) ?? string.Empty,
                VoucherTypeId = Convert.ToInt32(first["voucher_type_id"]),
                LedgerId = Convert.ToInt32(first["ledger_id"]),
                TotalAmount = Convert.ToDecimal(first["total_amount"]),
                TotalQty = Convert.ToDecimal(first["total_qty"]),
                VoucherDate = Convert.ToDateTime(first["voucher_date"]),
                UserId = Convert.ToInt32(first["user_id"]),
                BranchId = Convert.ToInt32(first["branch_id"])
            };

            foreach (DataRow row in data.Rows)
            {
                invoice.Details.Add(new Ip_DamageInvoiceDetail
                {
                    DamageDetailsId = Convert.ToInt64(row["damage_details_id"]),
                    StockItemId = Convert.ToInt32(row["stock_item_id"]),
                    ColorId = Convert.ToInt32(row["color_id"]),
                    Qty = Convert.ToDecimal(row["qty"]),
                    BoxNumber = Convert.ToString(row["box_number"]) ?? string.Empty,
                    Rate = Convert.ToDecimal(row["rate"]),
                    Amount = Convert.ToDecimal(row["amount"])
                });
            }
            return invoice;
        }

        public long CreateDamageMaster(Ip_DamageInvoice model)
        {
            object? result = _dbHelper.ExecuteScalar("SP_Damage_InsertMaster", new[]
            {
                new SqlParameter("@voucher_master_id", model.VoucherMasterId),
                new SqlParameter("@ledger_id", model.LedgerId),
                new SqlParameter("@user_id", model.UserId),
                new SqlParameter("@branch_id", model.BranchId),
                new SqlParameter("@row_date", model.VoucherDate)
            });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public long CreateDamageDetail(Ip_DamageInvoiceDetail model, long damageMasterId, int userId)
        {
            object? result = _dbHelper.ExecuteScalar("SP_Damage_InsertDetail", new[]
            {
                new SqlParameter("@damage_master_id", damageMasterId),
                new SqlParameter("@stock_item_id", model.StockItemId),
                new SqlParameter("@color_id", model.ColorId),
                new SqlParameter("@qty", model.Qty),
                new SqlParameter("@box_number", model.BoxNumber ?? string.Empty),
                new SqlParameter("@rate", model.Rate),
                new SqlParameter("@amount", model.Amount),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@row_date", DateTime.Now)
            });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public int UpdateDamageDetail(Ip_DamageInvoiceDetail model, int userId)
        {
            object? result = _dbHelper.ExecuteScalar("SP_Damage_UpdateDetail", new[]
            {
                new SqlParameter("@id", model.DamageDetailsId),
                new SqlParameter("@stock_item_id", model.StockItemId),
                new SqlParameter("@color_id", model.ColorId),
                new SqlParameter("@qty", model.Qty),
                new SqlParameter("@box_number", model.BoxNumber ?? string.Empty),
                new SqlParameter("@rate", model.Rate),
                new SqlParameter("@amount", model.Amount),
                new SqlParameter("@user_id", userId)
            });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public int DeleteDamageDetail(long detailId) => Convert.ToInt32(_dbHelper.ExecuteScalar(
            "SP_Damage_DeleteDetail", new[] { new SqlParameter("@id", detailId) }) ?? 0);

        public int DeleteDamageInvoice(long damageMasterId, int branchId) => Convert.ToInt32(_dbHelper.ExecuteScalar(
            "SP_Damage_Delete", new[]
            {
                new SqlParameter("@DamageMasterId", damageMasterId),
                new SqlParameter("@BranchId", branchId)
            }) ?? 0);

        #endregion

        #region purchase invoice
        public long CreateVoucherMaster(Ip_PurchaseInvoice obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@invoicenumber", obj.InvoiceNumber),
                new SqlParameter("@vouchertypeid", obj.VoucherTypeId),
                new SqlParameter("@ledgerid", obj.LedgerId),
                new SqlParameter("@totalamount", obj.TotalAmount),
                new SqlParameter("@totalqty", obj.TotalQty),
                new SqlParameter("@voucherdate", obj.VoucherDate),
                new SqlParameter("@userid", obj.UserId),
                new SqlParameter("@branchid", obj.BranchId),
                new SqlParameter("@paymentmode", obj.PaymentMode),
                new SqlParameter("@paymentledgerid", obj.PaymentLedgerId),
                new SqlParameter("@paymentamount", obj.PaymentAmount),
                new SqlParameter("@roundoff", obj.RoundOff),
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertVoucherMaster", parameters);
            return Convert.ToInt64(result);
        }

        public long CreatePurchaseInvoiceMaster(Ip_PurchaseInvoice obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@voucher_master_id", obj.VoucherMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
                new SqlParameter("@user_id", obj.UserId),
                new SqlParameter("@branch_id", obj.BranchId),

            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertPurchaseInvoiceMaster", parameters);
            return Convert.ToInt64(result);
        }

        public long CreatePurchaseInvoiceDetails(Ip_PurchaseInvoiceDetails obj, long purchaseinvoicemasterid, int userid)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@purchaseinvoicemasterid",purchaseinvoicemasterid),
                new SqlParameter("@stockitemid", obj.StockItemId),
                new SqlParameter("@colorid", obj.ColorId),
                new SqlParameter("@rate", obj.PurchaseRate),
                new SqlParameter("@amount", obj.Amount),
                new SqlParameter("@qty", obj.Qty),
                new SqlParameter("@boxnumber", obj.BoxNumber),
                new SqlParameter("@userid",userid),
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertPurchaseInvoiceDetails", parameters);
            return Convert.ToInt64(result);
        }
        public long CreateAccountLedgerPosting(Ip_FinanceEntry obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@voucher_master_id", obj.VoucherMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
                new SqlParameter("@voucher_type_id", obj.VoucherTypeId),
                new SqlParameter("@credit", obj.Credit),
                new SqlParameter("@debit", obj.Debit),
                new SqlParameter("@user_id", obj.UserId),
                new SqlParameter("@branch_id", obj.BranchId),
                new SqlParameter("@Delete_Status", obj.DeleteStatus),
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertAccountLedgerPosting", parameters);
            return Convert.ToInt64(result);
        }

        public bool UpdateVoucherMaster(Ip_PurchaseInvoice obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", obj.VoucherMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@total_qty", obj.TotalQty),
                new SqlParameter("@paymentmode", obj.PaymentMode),
                new SqlParameter("@paymentledgerid", obj.PaymentLedgerId),
                new SqlParameter("@paymentamount", obj.PaymentAmount),
                new SqlParameter("@roundoff", obj.RoundOff),

            };
            int rowsAffected = _dbHelper.ExecuteNonQuery("SP_UpdateVoucherMaster", parameters);
            return true;
        }

        public bool UpdatePurchaseInvoiceMaster(Ip_PurchaseInvoice obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", obj.PurchaseInvoiceMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdatePurchaseInvoiceMaster", parameters);
            return Convert.ToInt32(result) > 0;
        }

        public bool UpdatePurchaseInvoiceDetails(Ip_PurchaseInvoiceDetails obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", obj.PurchaseInvoiceDetailsId),
                new SqlParameter("@stockitemid", obj.StockItemId),
                new SqlParameter("@colorid", obj.ColorId),
                new SqlParameter("@rate", obj.PurchaseRate),
                new SqlParameter("@amount", obj.Amount),
                new SqlParameter("@qty", obj.Qty),
                new SqlParameter("@boxnumber", obj.BoxNumber),
            };

            object? result = _dbHelper.ExecuteScalar("SP_UpdatePurchaseInvoiceDetails", parameters);

            return Convert.ToInt32(result) > 0;
        }
        public DataTable GetAllPurchaseInvoice(IP_PurchaseInvoiceFilterModel model)
        {
            var invoiceNo = string.IsNullOrWhiteSpace(model.InvoiceNo) ? null : model.InvoiceNo.Trim();

            var parameters = new[]
            {
                new SqlParameter("@FromDate",  SqlDbType.Date)         { Value = model.FromDate.Date },
                new SqlParameter("@ToDate",    SqlDbType.Date)         { Value = model.ToDate.Date },
                new SqlParameter("@BranchId",  SqlDbType.Int)          { Value = model.BranchId },
                new SqlParameter("@IsAdmin",   SqlDbType.Int)          { Value = model.IsAdmin },
                new SqlParameter("@CompanyId", SqlDbType.Int)          { Value = model.CompanyId },
                new SqlParameter("@InvoiceNo", SqlDbType.NVarChar, 50) { Value = (object?)invoiceNo ?? DBNull.Value }
            };

            return _dbHelper.ExecuteDataTable("SP_GetAllPurchaseInvoice", parameters);
        }

        public SRVC_GetVoucherTypeLedgers_Model GetVoucherTypeLedgersById(int id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id),
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetVoucherTypeLedgersById", parameters);
            SRVC_GetVoucherTypeLedgers_Model obj = new SRVC_GetVoucherTypeLedgers_Model();
            if (dt.Rows.Count > 0)
            {
                obj.VoucherAccountLedgerId = Convert.ToInt32(dt.Rows[0]["voucher_account_ledger_id"]);
                obj.RoundOffLedgerId = Convert.ToInt32(dt.Rows[0]["round_Off_ledger_id"]);
            }
            return obj;
        }

        public Ip_PurchaseInvoice GetPurchaseInvoiceDetails(long vouchermaster)
        {
            SqlParameter[] parameters = { new SqlParameter("@Id", vouchermaster) };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetVoucherMasterDetails", parameters);
            Ip_PurchaseInvoice obj = new Ip_PurchaseInvoice();
            List<Ip_PurchaseInvoiceDetails> PiList = new List<Ip_PurchaseInvoiceDetails>();
            if (dt.Rows.Count > 0)
            {
                obj.VoucherMasterId = Convert.ToInt32(dt.Rows[0]["id"]);
                obj.InvoiceNumber = Convert.ToString(dt.Rows[0]["InvoiceNumber"]);
                obj.VoucherTypeId = Convert.ToInt32(dt.Rows[0]["VoucherTypeId"]);
                obj.VoucherDate = Convert.ToDateTime(dt.Rows[0]["VoucherDate"]);
                obj.LedgerId = Convert.ToInt32(dt.Rows[0]["LedgerId"]);
                obj.TotalAmount = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]);
                obj.TotalQty = Convert.ToDecimal(dt.Rows[0]["totalqty"]);
                obj.PaymentMode = Convert.ToString(dt.Rows[0]["PaymentMode"]);
                obj.PaymentLedgerId = Convert.ToInt32(dt.Rows[0]["PaymentLedgerId"]);
                obj.PaymentAmount = Convert.ToDecimal(dt.Rows[0]["PaymentAmount"]);
                obj.RoundOff = Convert.ToDecimal(dt.Rows[0]["RoundOff"]);
            }
            object? purchaseInvoiceMasterId = _dbHelper.ExecuteScalar(
                "SP_GetPurchaseInvoiceMasterIdByVoucherMaster",
                new[] { new SqlParameter("@voucher_master_id", vouchermaster) });
            if (purchaseInvoiceMasterId != null && purchaseInvoiceMasterId != DBNull.Value)
                obj.PurchaseInvoiceMasterId = Convert.ToInt64(purchaseInvoiceMasterId);

            SqlParameter[] parameter = { new SqlParameter("@Id", vouchermaster) };
            DataTable dtItems = _dbHelper.ExecuteDataTable("SP_GetPurchaseInvoiceDetailsByVoucherMaster", parameter);
            if (dtItems.Rows.Count > 0)
            {
                foreach (DataRow row in dtItems.Rows)
                {
                    Ip_PurchaseInvoiceDetails objpi = new Ip_PurchaseInvoiceDetails();
                    objpi.PurchaseInvoiceDetailsId = Convert.ToInt64(row["PurchaseInvoiceDetailsId"]);
                    objpi.StockItemId = Convert.ToInt32(row["StockItemId"]);
                    objpi.ColorId = Convert.ToInt32(row["ColorId"]);
                    objpi.Amount = Convert.ToDecimal(row["TotalAmount"]);
                    objpi.PurchaseRate = Convert.ToDecimal(row["PurchaseRate"]);
                    objpi.Qty = Convert.ToDecimal(row["Qty"]);
                    objpi.BoxNumber = Convert.ToString(row["box_number"]);
                    PiList.Add(objpi);
                }
            }
            obj.purchaseInvoiceDetails = PiList;
            return obj;
        }
        public List<CommonBarcodePostingIdModel> GetPurchaseInvoiceDetailIds(long masterId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@masterId", masterId)
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_PurchaseInvoiceDetailsGetIdsByMasterId", parameters);
            List<CommonBarcodePostingIdModel> ids = new List<CommonBarcodePostingIdModel>();
            foreach (DataRow row in dt.Rows)
            {
                CommonBarcodePostingIdModel obj = new CommonBarcodePostingIdModel();
                obj.Id = Convert.ToInt64(row["id"]);
                ids.Add(obj);
            }
            return ids;
        }

        public void DeleteAccountLedgerPosting(long vouchermaster)
        {
            SqlParameter[] parameters = { new SqlParameter("@Id", vouchermaster) };
            _dbHelper.ExecuteDataTable("SP_UpdateDeleteStatusAccountLedgerPosting", parameters);
        }
        public void DeletePurchaseInvoiceDetails(long id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id)
            };
            _dbHelper.ExecuteDataTable("SP_PurchaseInvoiceDetailsDelete", parameters);
        }

        public void DeleteBarcodeDetails(long id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id)
            };
            _dbHelper.ExecuteDataTable("SP_BarcodeDetailsDelete", parameters);
        }

        #endregion

        #region Sales invoice
        public long CreateSalesInvoiceMaster(Ip_SalesInvoice obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@voucher_master_id", obj.VoucherMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
                new SqlParameter("@user_id", obj.UserId),
                new SqlParameter("@branch_id", obj.BranchId),
                new SqlParameter("@row_date", obj.VoucherDate)
            };

            object? result = _dbHelper.ExecuteScalar("SP_InsertSalesInvoiceMaster", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public long CreateSalesInvoiceDetails(Ip_SalesInvoiceDetails obj, long salesInvoiceMasterId, int userId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_invoice_master_id", salesInvoiceMasterId),
                new SqlParameter("@stock_item_id", obj.StockItemId),
                new SqlParameter("@color_id", obj.ColorId),
                new SqlParameter("@rate", obj.Rate),
                new SqlParameter("@amount", obj.Amount),
                new SqlParameter("@qty", obj.Qty),
                new SqlParameter("@boxnumber", obj.BoxNumber),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@row_date", DateTime.Now),
            };

            object? result = _dbHelper.ExecuteScalar("SP_InsertSalesInvoiceDetails", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public DataTable GetAllSalesInvoice(IP_SalesInvoiceFilterModel model)
        {
            var parameters = new[]
            {
                new SqlParameter("@FromDate", SqlDbType.DateTime){Value = model.FromDate.Date},
                new SqlParameter("@ToDate", SqlDbType.DateTime){Value = model.ToDate.Date.AddDays(1).AddTicks(-1)},
                new SqlParameter("@BranchId",  SqlDbType.Int)  { Value = model.BranchId },
                new SqlParameter("@IsAdmin",   SqlDbType.Int)  { Value = model.IsAdmin },
                new SqlParameter("@CompanyId", SqlDbType.Int)  { Value = model.CompanyId },
                new SqlParameter("@InvoiceNo", SqlDbType.NVarChar, 50)  { Value = (object?)model.InvoiceNo ?? DBNull.Value }
            };

            return _dbHelper.ExecuteDataTable("SP_GetAllSalesInvoice", parameters);
        }

        public Ip_SalesInvoice GetSalesInvoiceDetails(long salesInvoiceMasterId)
        {
            DataTable data = _dbHelper.ExecuteDataTable(
                "SP_GetSalesInvoiceDetailsForEdit",
                new[] { new SqlParameter("@sales_invoice_master_id", salesInvoiceMasterId) });
            if (data.Rows.Count == 0)
                return null;

            DataRow first = data.Rows[0];
            var result = new Ip_SalesInvoice
            {
                SalesInvoiceMasterId = Convert.ToInt64(first["sales_invoice_master_id"]),
                VoucherMasterId = Convert.ToInt64(first["voucher_master_id"]),
                InvoiceNumber = Convert.ToString(first["invoice_number"]) ?? string.Empty,
                VoucherTypeId = Convert.ToInt32(first["voucher_type_id"]),
                LedgerId = Convert.ToInt32(first["ledger_id"]),
                BranchId = Convert.ToInt32(first["branch_id"]),
                UserId = Convert.ToInt32(first["user_id"]),
                VoucherDate = Convert.ToDateTime(first["voucher_date"]),
                TotalAmount = Convert.ToDecimal(first["total_amount"]),
                TotalQty = Convert.ToDecimal(first["total_qty"]),
                PaymentMode = Convert.ToString(first["PaymentMode"]),
                PaymentLedgerId = Convert.ToInt32(first["PaymentLedgerId"]),
                PaymentAmount = Convert.ToDecimal(first["PaymentAmount"]),
                RoundOff = Convert.ToDecimal(first["RoundOff"]),
            };

            foreach (DataRow row in data.Rows)
            {
                result.SalesInvoiceDetails.Add(new Ip_SalesInvoiceDetails
                {
                    SalesInvoiceDetailsId = Convert.ToInt64(row["sales_invoice_details_id"]),
                    StockItemId = Convert.ToInt32(row["stock_item_id"]),
                    ColorId = Convert.ToInt32(row["color_id"]),
                    Rate = Convert.ToDecimal(row["rate"]),
                    Amount = Convert.ToDecimal(row["amount"]),
                    Qty = Convert.ToDecimal(row["qty"]),
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    BoxNumber = Convert.ToString(row["box_number"]) ?? string.Empty,
                    Color = Convert.ToString(row["color"]) ?? string.Empty,
                });
            }
            return result;
        }

        public bool UpdateSalesInvoiceMaster(Ip_SalesInvoice obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_invoice_master_id", obj.SalesInvoiceMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateSalesInvoiceMaster", parameters);
            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        public bool UpdateSalesInvoiceDetails(Ip_SalesInvoiceDetails obj, int userId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_invoice_details_id", obj.SalesInvoiceDetailsId),
                new SqlParameter("@rate", obj.Rate),
                new SqlParameter("@amount", obj.Amount),
                new SqlParameter("@boxnumber", obj.BoxNumber),
                new SqlParameter("@qty", obj.Qty),
                new SqlParameter("@stockitemid", obj.StockItemId),
                new SqlParameter("@colorid", obj.ColorId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateSalesInvoiceDetails", parameters);
            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }
        public List<CommonBarcodePostingIdModel> GetSalesInvoiceDetailIds(long masterId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@masterId", masterId)
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_SalesInvoiceDetailsGetIdsByMasterId", parameters);
            List<CommonBarcodePostingIdModel> ids = new List<CommonBarcodePostingIdModel>();
            foreach (DataRow row in dt.Rows)
            {
                ids.Add(new CommonBarcodePostingIdModel
                {
                    Id = Convert.ToInt64(row["id"])
                });
            }
            return ids;
        }
        public void DeleteSalesInvoiceDetails(long id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id)
            };
            _dbHelper.ExecuteDataTable("SP_SalesInvoiceDetailsDelete", parameters);
        }

        public int DeleteSalesInvoice(long salesInvoiceMasterId, int branchId)
        {
            object? result = _dbHelper.ExecuteScalar("SP_DeleteSalesInvoice", new[]
            {
                new SqlParameter("@SalesInvoiceMasterId", SqlDbType.BigInt) { Value = salesInvoiceMasterId },
                new SqlParameter("@BranchId", SqlDbType.Int) { Value = branchId }
            });
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        #endregion

        #region Sales return
        public long CreateSalesReturnMaster(Ip_SalesReturn obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@voucher_master_id", obj.VoucherMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
                new SqlParameter("@user_id", obj.UserId),
                new SqlParameter("@branch_id", obj.BranchId),
            };

            object? result = _dbHelper.ExecuteScalar("SP_InsertSalesReturnMaster", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public long CreateSalesReturnDetails(Ip_SalesReturnDetails obj, long salesReturnMasterId, int userId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_return_master_id", salesReturnMasterId),
                new SqlParameter("@stock_item_id", obj.StockItemId),
                new SqlParameter("@color_id", obj.ColorId),
                new SqlParameter("@rate", obj.Rate),
                new SqlParameter("@amount", obj.Amount),
                new SqlParameter("@qty", obj.TotalQty),
                new SqlParameter("@boxnumber", obj.BoxNUmber),
                new SqlParameter("@user_id", userId),
            };

            object? result = _dbHelper.ExecuteScalar("SP_InsertSalesReturnDetails", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public DataTable GetAllSalesReturn(IP_SalesReturnFilterModel model)
        {
            var parameters = new[]
            {
        new SqlParameter("@FromDate",  SqlDbType.DateTime)          { Value = model.FromDate.Date },
        new SqlParameter("@ToDate",    SqlDbType.DateTime)          { Value = model.ToDate.Date },
        new SqlParameter("@BranchId",  SqlDbType.Int)               { Value = model.BranchId },
        new SqlParameter("@IsAdmin",   SqlDbType.Int)               { Value = model.IsAdmin },
        new SqlParameter("@CompanyId", SqlDbType.Int)               { Value = model.CompanyId },
        new SqlParameter("@InvoiceNo", SqlDbType.NVarChar, 50)      { Value = (model.InvoiceNo ?? "").Trim() }
    };

            return _dbHelper.ExecuteDataTable("SP_GetAllSalesReturn", parameters);
        }

        public Ip_SalesReturn GetSalesReturnById(long salesReturnMasterId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_return_master_id", salesReturnMasterId)
            };

            DataTable data = _dbHelper.ExecuteDataTable("SP_GetSalesReturnById", parameters);
            if (data.Rows.Count == 0)
                return null;

            DataRow first = data.Rows[0];
            var result = new Ip_SalesReturn
            {
                SalesReturnMasterId = Convert.ToInt64(first["sales_return_master_id"]),
                VoucherMasterId = Convert.ToInt64(first["voucher_master_id"]),
                InvoiceNumber = Convert.ToString(first["invoice_number"]) ?? string.Empty,
                VoucherTypeId = Convert.ToInt32(first["voucher_type_id"]),
                LedgerId = Convert.ToInt32(first["ledger_id"]),
                BranchId = Convert.ToInt32(first["branch_id"]),
                UserId = Convert.ToInt32(first["user_id"]),
                VoucherDate = Convert.ToDateTime(first["voucher_date"]),
                TotalAmount = Convert.ToDecimal(first["total_amount"]),
                TotalQty = Convert.ToDecimal(first["total_qty"]),
                PaymentMode = Convert.ToString(first["PaymentMode"]),
                PaymentLedgerId = Convert.ToInt32(first["PaymentLedgerId"]),
                PaymentAmount = Convert.ToDecimal(first["PaymentAmount"]),
                RoundOff = Convert.ToDecimal(first["RoundOff"]),
            };

            foreach (DataRow row in data.Rows)
            {
                result.SalesReturnDetails.Add(new Ip_SalesReturnDetails
                {
                    SalesReturnDetailsId = Convert.ToInt64(row["sales_return_details_id"]),
                    StockItemId = Convert.ToInt32(row["stock_item_id"]),
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    ColorId = Convert.ToInt32(row["color_id"]),
                    ColorName = Convert.ToString(row["color_name"]) ?? string.Empty,
                    Rate = Convert.ToDecimal(row["rate"]),
                    Amount = Convert.ToDecimal(row["amount"]),
                    TotalQty = Convert.ToDecimal(row["qty"]),
                    BoxNUmber = Convert.ToString(row["box_number"]),
                });
            }

            return result;
        }

        public bool UpdateSalesReturnMaster(Ip_SalesReturn obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_return_master_id", obj.SalesReturnMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
            };

            object? result = _dbHelper.ExecuteScalar("SP_UpdateSalesReturnMaster", parameters);
            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        public bool UpdateSalesReturnDetails(Ip_SalesReturnDetails obj, int userId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_return_details_id", obj.SalesReturnDetailsId),
                new SqlParameter("@rate", obj.Rate),
                new SqlParameter("@amount", obj.Amount),
                new SqlParameter("@qty", obj.TotalQty),
                new SqlParameter("@boxnumber", obj.BoxNUmber),
                new SqlParameter("@stockitemid", obj.StockItemId),
                new SqlParameter("@colorid", obj.ColorId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateSalesReturnDetails", parameters);
            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }
        public List<CommonBarcodePostingIdModel> GetSalesReturnDetailIds(long masterId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@masterId", masterId)
            };

            DataTable dt = _dbHelper.ExecuteDataTable("SP_SalesReturnDetailsGetIdsByMasterId", parameters);

            List<CommonBarcodePostingIdModel> ids = new List<CommonBarcodePostingIdModel>();
            foreach (DataRow row in dt.Rows)
            {
                ids.Add(new CommonBarcodePostingIdModel
                {
                    Id = Convert.ToInt64(row["id"])
                });
            }
            return ids;
        }

        public void DeleteSalesReturnDetails(long id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id)
            };
            _dbHelper.ExecuteDataTable("SP_SalesReturnDetailsDelete", parameters);
        }

        #endregion

        #region Purchase return
        public long CreatePurchaseReturnMaster(Ip_PurchaseReturn obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@voucher_master_id", obj.VoucherMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
                new SqlParameter("@user_id", obj.UserId),
                new SqlParameter("@branch_id", obj.BranchId),
                new SqlParameter("@row_date", obj.VoucherDate)
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertPurchaseReturnMaster", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public long CreatePurchaseReturnDetails(Ip_PurchaseReturnDetails obj, long purchaseReturnMasterId, int userId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@purchase_return_master_id", purchaseReturnMasterId),
                new SqlParameter("@stock_item_id", obj.StockItemId),
                new SqlParameter("@color_id", obj.ColorId),
                new SqlParameter("@rate", obj.Rate),
                new SqlParameter("@amount", obj.Amount),
                new SqlParameter("@qty", obj.Qty),
                new SqlParameter("@boxnumber", obj.BoxNumber),
                new SqlParameter("@user_id", userId)
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertPurchaseReturnDetails", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public DataTable GetAllPurchaseReturn(IP_SalesReturnFilterModel model)
        {
            var parameters = new[]
            {
        new SqlParameter("@FromDate",  SqlDbType.DateTime)     { Value = model.FromDate.Date },
        new SqlParameter("@ToDate",    SqlDbType.DateTime)     { Value = model.ToDate.Date },
        new SqlParameter("@BranchId",  SqlDbType.Int)          { Value = model.BranchId },
        new SqlParameter("@IsAdmin",   SqlDbType.Int)          { Value = model.IsAdmin },
        new SqlParameter("@CompanyId", SqlDbType.Int)          { Value = model.CompanyId },
        new SqlParameter("@InvoiceNo", SqlDbType.NVarChar, 50) { Value = (model.InvoiceNo ?? "").Trim() }
    };

            return _dbHelper.ExecuteDataTable("SP_GetAllPurchaseReturn", parameters);
        }

        public Ip_PurchaseReturn GetPurchaseReturnById(long purchaseReturnMasterId)
        {
            SqlParameter[] parameters = { new SqlParameter("@purchase_return_master_id", purchaseReturnMasterId) };
            DataTable data = _dbHelper.ExecuteDataTable("SP_GetPurchaseReturnById", parameters);
            if (data.Rows.Count == 0)
                return null;

            DataRow first = data.Rows[0];
            var result = new Ip_PurchaseReturn
            {
                PurchaseReturnMasterId = Convert.ToInt64(first["purchase_return_master_id"]),
                VoucherMasterId = Convert.ToInt64(first["voucher_master_id"]),
                InvoiceNumber = Convert.ToString(first["invoice_number"]) ?? string.Empty,
                VoucherTypeId = Convert.ToInt32(first["voucher_type_id"]),
                LedgerId = Convert.ToInt32(first["ledger_id"]),
                BranchId = Convert.ToInt32(first["branch_id"]),
                UserId = Convert.ToInt32(first["user_id"]),
                VoucherDate = Convert.ToDateTime(first["voucher_date"]),
                TotalAmount = Convert.ToDecimal(first["total_amount"]),
                TotalQty = Convert.ToDecimal(first["total_qty"]),
                LedgerName = Convert.ToString(first["ledger_name"]),
                PaymentMode = Convert.ToString(first["PaymentMode"]),
                PaymentLedgerId = Convert.ToInt32(first["PaymentLedgerId"]),
                PaymentAmount = Convert.ToDecimal(first["PaymentAmount"]),
                RoundOff = Convert.ToDecimal(first["RoundOff"]),
            };

            foreach (DataRow row in data.Rows)
            {
                result.PurchaseReturnDetails.Add(new Ip_PurchaseReturnDetails
                {
                    PurchaseReturnDetailsId = Convert.ToInt64(row["purchase_return_details_id"]),
                    StockItemId = Convert.ToInt32(row["stock_item_id"]),
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    ColorId = Convert.ToInt32(row["color_id"]),
                    ColorName = Convert.ToString(row["color_name"]) ?? string.Empty,
                    Rate = Convert.ToDecimal(row["rate"]),
                    Amount = Convert.ToDecimal(row["amount"]),
                    Qty = Convert.ToDecimal(row["qty"]),
                    BoxNumber = Convert.ToString(row["box_number"]) ?? string.Empty
                });
            }
            return result;
        }

        public bool UpdatePurchaseReturnMaster(Ip_PurchaseReturn obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@purchase_return_master_id", obj.PurchaseReturnMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdatePurchaseReturnMaster", parameters);
            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }

        public bool UpdatePurchaseReturnDetails(Ip_PurchaseReturnDetails obj, int userId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@purchase_return_details_id", obj.PurchaseReturnDetailsId),
                new SqlParameter("@rate", obj.Rate),
                new SqlParameter("@amount", obj.Amount),
                new SqlParameter("@qty", obj.Qty),
                new SqlParameter("@boxnumber", obj.BoxNumber),
                new SqlParameter("@stockitemid", obj.StockItemId),
                new SqlParameter("@colorid", obj.ColorId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdatePurchaseReturnDetails", parameters);
            return result != null && result != DBNull.Value && Convert.ToBoolean(result);
        }
        public List<CommonBarcodePostingIdModel> GetPurchaseReturnDetailIds(long masterId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@masterId", masterId)
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_PurchaseReturnDetailsGetIdsByMasterId", parameters);
            List<CommonBarcodePostingIdModel> ids = new List<CommonBarcodePostingIdModel>();
            foreach (DataRow row in dt.Rows)
            {
                ids.Add(new CommonBarcodePostingIdModel
                {
                    Id = Convert.ToInt64(row["id"])
                });
            }
            return ids;
        }
        public void DeletePurchaseReturnDetails(long id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id)
            };
            _dbHelper.ExecuteDataTable("SP_PurchaseReturnDetailsDelete", parameters);
        }
        #endregion

        #region Common Methods
        public string GenerateInvoiceNumber(int branchId, string prefix)
        {
            SqlParameter[] parameters =
                {
                    new SqlParameter("@branch_id", branchId),
                    new SqlParameter("@prefix", prefix),
                };
            object? result = _dbHelper.ExecuteScalar("SP_GenerateInvoiceNumber", parameters);
            return Convert.ToString(result) ?? string.Empty;
        }
        public string GeneratePaymentInvoiceNumber(int branchId, string prefix)
        {
            SqlParameter[] parameters =
                {
                    new SqlParameter("@branch_id", branchId),
                    new SqlParameter("@prefix", prefix),
                };
            object? result = _dbHelper.ExecuteScalar("SP_GeneratePaymentInvoiceNumber", parameters);
            return Convert.ToString(result) ?? string.Empty;
        }
        public string GenerateReceiptInvoiceNumber(int branchId, string prefix)
        {
            SqlParameter[] parameters =
                {
                    new SqlParameter("@branch_id", branchId),
                    new SqlParameter("@prefix", prefix),
                };
            object? result = _dbHelper.ExecuteScalar("SP_GenerateReceiptInvoiceNumber", parameters);
            return Convert.ToString(result) ?? string.Empty;
        }
        #endregion

        #region SalesReport
        public List<Ip_SalesSummaryReport> GetSalesSummaryReport(DateTime fromDate, DateTime toDate, int branchId, int companyId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@from_date", fromDate),
                new SqlParameter("@to_date", toDate),
                new SqlParameter("@branch_id", branchId),
                new SqlParameter("@company_id", companyId)
            };

            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetSalesSummaryReport", parameters);
            List<Ip_SalesSummaryReport> reportList = new List<Ip_SalesSummaryReport>();

            if (dt == null || dt.Rows.Count == 0)
                return reportList;

            int slNo = 1;
            foreach (DataRow row in dt.Rows)
            {
                reportList.Add(new Ip_SalesSummaryReport
                {
                    SlNo = slNo++,
                    InvoiceNumber = Convert.ToString(row["invoice_number"]) ?? string.Empty,
                    TransactionDate = row["voucher_date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["voucher_date"]),
                    CreatedUser = Convert.ToString(row["created_user"]) ?? string.Empty,
                    TotalAmount = row["total_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_amount"]),
                    TotalQty = row["total_qty"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_qty"]),
                    Discount = row["roundoff"] == DBNull.Value ? 0 : Convert.ToDecimal(row["roundoff"]),
                    SalesInvoiceMasterId = row["sales_invoice_master_id"] == DBNull.Value ? 0 : Convert.ToInt64(row["sales_invoice_master_id"])
                });
            }

            return reportList;
        }

        public List<Ip_SalesInvoiceDetailReport> GetSalesInvoiceDetailsReport(long salesInvoiceMasterId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_invoice_master_id", salesInvoiceMasterId)
            };

            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetSalesInvoiceDetailsReport", parameters);
            List<Ip_SalesInvoiceDetailReport> reportList = new List<Ip_SalesInvoiceDetailReport>();

            if (dt == null || dt.Rows.Count == 0)
                return reportList;

            int slNo = 1;
            foreach (DataRow row in dt.Rows)
            {
                reportList.Add(new Ip_SalesInvoiceDetailReport
                {
                    SlNo = slNo++,
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    BoxNumber = Convert.ToString(row["box_number"]) ?? string.Empty,
                    Rate = row["rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["rate"]),
                    TotalAmount = row["amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["amount"]),
                    TotalQty = row["qty"] == DBNull.Value ? 0 : Convert.ToDecimal(row["qty"])
                });
            }

            return reportList;
        }
        #endregion

        #region PurchaseReport
        public List<Ip_PurchaseSummaryReport> GetPurchaseSummaryReport(DateTime fromDate, DateTime toDate, int branchId, int companyId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@from_date", fromDate),
                new SqlParameter("@to_date", toDate),
                new SqlParameter("@branch_id", branchId),
                new SqlParameter("@company_id", companyId)
            };

            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetPurchaseSummaryReport", parameters);
            List<Ip_PurchaseSummaryReport> reportList = new List<Ip_PurchaseSummaryReport>();

            if (dt == null || dt.Rows.Count == 0)
                return reportList;

            int slNo = 1;
            foreach (DataRow row in dt.Rows)
            {
                reportList.Add(new Ip_PurchaseSummaryReport
                {
                    SlNo = slNo++,
                    InvoiceNumber = Convert.ToString(row["invoice_number"]) ?? string.Empty,
                    TransactionDate = row["voucher_date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["voucher_date"]),
                    CreatedUser = Convert.ToString(row["created_user"]) ?? string.Empty,
                    TotalAmount = row["total_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_amount"]),
                    Discount = row["roundoff"] == DBNull.Value ? 0 : Convert.ToDecimal(row["roundoff"]),
                    TotalQty = row["total_qty"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_qty"]),
                    PurchaseInvoiceMasterId = row["purchase_invoice_master_id"] == DBNull.Value ? 0 : Convert.ToInt64(row["purchase_invoice_master_id"])
                });
            }

            return reportList;
        }

        public List<Ip_PurchaseInvoiceDetailReport> GetPurchaseInvoiceDetailsReport(long purchaseInvoiceMasterId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@purchase_invoice_master_id", purchaseInvoiceMasterId)
            };

            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetPurchaseInvoiceDetailsReport", parameters);
            List<Ip_PurchaseInvoiceDetailReport> reportList = new List<Ip_PurchaseInvoiceDetailReport>();

            if (dt == null || dt.Rows.Count == 0)
                return reportList;

            int slNo = 1;
            foreach (DataRow row in dt.Rows)
            {
                reportList.Add(new Ip_PurchaseInvoiceDetailReport
                {
                    SlNo = slNo++,
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    BoxNumber = Convert.ToString(row["box_number"]) ?? string.Empty,
                    Rate = row["rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["rate"]),
                    TotalAmount = row["amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["amount"]),
                    TotalQty = row["qty"] == DBNull.Value ? 0 : Convert.ToDecimal(row["qty"])
                });
            }

            return reportList;
        }
        #endregion

        #region ProfitAndLossReport
        public Ip_ProfitLossReport GetProfitLossReport(DateTime fromDate, DateTime toDate, int branchId, int companyId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@from_date", fromDate.Date),
                new SqlParameter("@to_date", toDate.Date),
                new SqlParameter("@branch_id", branchId),
                new SqlParameter("@company_id", companyId)
            };

            DataSet dataSet = _dbHelper.ExecuteDataSet("SP_GetProfitLossReport", parameters);
            Ip_ProfitLossReport report = new Ip_ProfitLossReport
            {
                FromDate = fromDate.Date,
                ToDate = toDate.Date
            };

            if (dataSet == null || dataSet.Tables.Count == 0)
                return report;

            if (dataSet.Tables[0].Rows.Count > 0)
            {
                DataRow row = dataSet.Tables[0].Rows[0];
                report.TotalIncome = row["total_income"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_income"]);
                report.TotalExpenses = row["total_expenses"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_expenses"]);
                report.GrossProfit = row["gross_profit"] == DBNull.Value ? 0 : Convert.ToDecimal(row["gross_profit"]);
                report.NetProfit = row["net_profit"] == DBNull.Value ? 0 : Convert.ToDecimal(row["net_profit"]);
                report.ProfitLossPercentage = row["profit_loss_percentage"] == DBNull.Value ? 0 : Convert.ToDecimal(row["profit_loss_percentage"]);
            }

            if (dataSet.Tables.Count > 1)
            {
                int slNo = 1;
                foreach (DataRow row in dataSet.Tables[1].Rows)
                {
                    report.Details.Add(new Ip_ProfitLossDetail
                    {
                        SlNo = slNo++,
                        TransactionDate = row["transaction_date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["transaction_date"]),
                        InvoiceNumber = Convert.ToString(row["invoice_number"]) ?? string.Empty,
                        TransactionType = Convert.ToString(row["transaction_type"]) ?? string.Empty,
                        Description = Convert.ToString(row["description"]) ?? string.Empty,
                        Amount = row["amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["amount"])
                    });
                }
            }

            return report;
        }
        #endregion

        #region Stock report
        public List<Ip_StockReport> GetStockReport(int branchId, int companyId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@branchId", branchId),
                new SqlParameter("@companyId", companyId)
            };

            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetStockReport", parameters);
            List<Ip_StockReport> reportList = new List<Ip_StockReport>();

            if (dt == null || dt.Rows.Count == 0)
                return reportList;

            int slNo = 1;
            foreach (DataRow row in dt.Rows)
            {
                reportList.Add(new Ip_StockReport
                {
                    SlNo = slNo++,
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    BoxNumber = Convert.ToString(row["Box_number"]) ?? string.Empty,
                    TotalQty = row["Qty"] == DBNull.Value ? 0 : Convert.ToDecimal(row["Qty"])
                });
            }
            return reportList;
        }


        #endregion
    }
}
