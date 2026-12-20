using BCrypt.Net;
using Microsoft.Data.SqlClient;
using KIWI.Models.IpModels;
using System.Data;
using System.Net;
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

        public DataTable GetAllBranch()
        {
            return _dbHelper.ExecuteDataTable("sp_GetAllBranch");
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
        public DataTable GetAll()
        {
            return _dbHelper.ExecuteDataTable("SP_ItemGroup_GetAll");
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
                new SqlParameter("@IsActive", model.IsActive)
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
                new SqlParameter("@DesignstyleId", model.DesignstyleId),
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
                new SqlParameter("@Code", model.Code ?? ""),
                new SqlParameter("@UserId", model.UserId),
                new SqlParameter("@RowDate", model.UpdatedDate),
                new SqlParameter("@IsActive", model.IsActive)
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
        public DataTable GetAllSizes(int branchId, int companyId) => _dbHelper.ExecuteDataTable("SP_Size_GetAll", new[]
        {
            new SqlParameter("@BranchId", branchId),
            new SqlParameter("@CompanyId", companyId)
        });

        public int CreateSize(Ip_Size model)
        {
            return Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Size_Create", new SqlParameter[]
            {
                new("@Name", model.Name), new("@Code", model.Code),
                new("@UserId", model.UserId), new("@CreatedDate", model.CreatedDate)
            }));
        }

        public Ip_Size GetSizeById(int id) => MapSize(_dbHelper.ExecuteDataTable("SP_Size_GetById", new[] { new SqlParameter("@Id", id) }));

        public int UpdateSize(Ip_Size model)
        {
            return Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Size_Update", new SqlParameter[]
            {
                new("@Id", model.Id), new("@Name", model.Name), new("@Code", model.Code)
            }));
        }

        public int DeleteSize(int id) => Convert.ToInt32(_dbHelper.ExecuteScalar("SP_Size_Delete", new[] { new SqlParameter("@Id", id) }));

        public DataTable GetAllColors(int branchId, int companyId) => _dbHelper.ExecuteDataTable("SP_Color_GetAll", new[]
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

        public DataTable GetAllDesignStyles() => _dbHelper.ExecuteDataTable("SP_DesignStyle_GetAll");

        public int CreateDesignStyle(Ip_DesignStyle model)
        {
            return Convert.ToInt32(_dbHelper.ExecuteScalar("SP_DesignStyle_Create", new SqlParameter[]
            {
                new("@Name", model.Name), new("@Code", model.Code),
                new("@UserId", model.UserId), new("@CreatedDate", model.CreatedDate)
            }));
        }

        public Ip_DesignStyle GetDesignStyleById(int id) => MapDesignStyle(_dbHelper.ExecuteDataTable("SP_DesignStyle_GetById", new[] { new SqlParameter("@Id", id) }));

        public int UpdateDesignStyle(Ip_DesignStyle model)
        {
            return Convert.ToInt32(_dbHelper.ExecuteScalar("SP_DesignStyle_Update", new SqlParameter[]
            {
                new("@Id", model.Id), new("@Name", model.Name), new("@Code", model.Code)
            }));
        }

        public int DeleteDesignStyle(int id) => Convert.ToInt32(_dbHelper.ExecuteScalar("SP_DesignStyle_Delete", new[] { new SqlParameter("@Id", id) }));

        private static Ip_Size MapSize(DataTable data)
        {
            if (data.Rows.Count == 0) return null;
            var row = data.Rows[0];
            return new Ip_Size { Id = Convert.ToInt32(row["id"]), Name = row["name"].ToString() ?? "", Code = row["code"].ToString() ?? "", CreatedDate = Convert.ToDateTime(row["created_date"]), UserId = Convert.ToInt32(row["user_id"]) };
        }

        private static Ip_Color MapColor(DataTable data)
        {
            if (data.Rows.Count == 0) return null;
            var row = data.Rows[0];
            return new Ip_Color { Id = Convert.ToInt32(row["id"]), Name = row["name"].ToString() ?? "", Code = row["code"].ToString() ?? "", CreatedDate = Convert.ToDateTime(row["created_date"]), UserId = Convert.ToInt32(row["user_id"]) };
        }

        private static Ip_DesignStyle MapDesignStyle(DataTable data)
        {
            if (data.Rows.Count == 0) return null;
            var row = data.Rows[0];
            return new Ip_DesignStyle { Id = Convert.ToInt32(row["id"]), Name = row["name"].ToString() ?? "", Code = row["code"].ToString() ?? "", CreatedDate = Convert.ToDateTime(row["created_date"]), UserId = Convert.ToInt32(row["user_id"]) };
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
               new SqlParameter("@ServiceAccountLedgerId", model.ServiceAccountLedgerId),
               new SqlParameter("@DiscountLedgerId", model.DiscountLedgerId),
               new SqlParameter("@RoundOffLedgerId", model.RoundOffLedgerId),
               new SqlParameter("@OtherServiceAccountLedgerId", model.OtherServiceAccountLedgerId),
               new SqlParameter("@UserId", model.UserId),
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
                new SqlParameter("@ServiceAccountLedgerId", model.ServiceAccountLedgerId),
                new SqlParameter("@DiscountLedgerId", model.DiscountLedgerId),
                new SqlParameter("@RoundOffLedgerId", model.RoundOffLedgerId),
                new SqlParameter("@OtherServiceAccountLedgerId", model.OtherServiceAccountLedgerId),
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
                obj.ServiceAccountLedgerId = Convert.ToInt32(dt.Rows[0]["service_account_ledger_id"]);
                obj.ServiceLedgerName = dt.Rows[0]["serviceledgername"].ToString();
                obj.DiscountLedgerId = Convert.ToInt32(dt.Rows[0]["discount_ledger_id"]);
                obj.DiscountLedgerName = dt.Rows[0]["discountledgername"].ToString();
                obj.RoundOffLedgerId = Convert.ToInt32(dt.Rows[0]["roundOff_ledger_id"]);
                obj.RoundOffLedgerName = dt.Rows[0]["roundoffledgername"].ToString();
                obj.OtherServiceAccountLedgerId = Convert.ToInt32(dt.Rows[0]["other_service_accountledger_id"]);
                obj.OtherServiceLedgerName = dt.Rows[0]["otherserviceledgername"].ToString();
            }
            return obj;
        }

        public DataTable GetSalesAccountLedgers()
        {
            return _dbHelper.ExecuteDataTable("SP_GetSalesAccountLedgers", null);
        }

        public DataTable GetServiceAccountLedgers()
        {
            return _dbHelper.ExecuteDataTable("SP_GetServiceAccountLedgers", null);
        }

        public DataTable GetOtherServiceAccountLedgers()
        {
            return _dbHelper.ExecuteDataTable("SP_GetOtherServiceAccountLedgers", null);
        }

        public DataTable GetDiscountAccountLedgers()
        {
            return _dbHelper.ExecuteDataTable("SP_GetDiscountAccountLedgers", null);
        }

        public DataTable GetRoundOffAccountLedgers()
        {
            return _dbHelper.ExecuteDataTable("SP_GetRoundOffAccountLedgers", null);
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
                ServiceAccountLedgerId = Convert.ToInt32(row["service_account_ledger_id"]),
                DiscountLedgerId = Convert.ToInt32(row["discount_ledger_id"]),
                RoundOffLedgerId = Convert.ToInt32(row["roundOff_ledger_id"]),
                OtherServiceAccountLedgerId = Convert.ToInt32(row["other_service_accountledger_id"])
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
        new SqlParameter("@ServiceAccountLedgerId", model.ServiceAccountLedgerId),
        new SqlParameter("@DiscountLedgerId", model.DiscountLedgerId),
        new SqlParameter("@RoundOffLedgerId", model.RoundOffLedgerId),
        new SqlParameter("@OtherServiceAccountLedgerId", model.OtherServiceAccountLedgerId),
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
               new SqlParameter("@state",model.State),
               new SqlParameter("@gst_number",model.GstNumber),
               new SqlParameter("@is_active",model.IsActive),
               new SqlParameter("@user_id",model.UserId),
            };

            object? result = _dbHelper.ExecuteScalar("SP_CreateLedger", parameters);

            return Convert.ToInt32(result);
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
               new SqlParameter("@state",model.State),
               new SqlParameter("@gst_number",model.GstNumber),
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

        public DataTable GetAllLedger(int branchId, int companyId, string ledgerType)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@branchId", branchId),
                new SqlParameter("@companyId", companyId),
                new SqlParameter("@ledgerType", ledgerType)
            };
            return _dbHelper.ExecuteDataTable("SP_GetAllLedger", parameters);
        }

        public List<Ip_LedgerReport> GetLedgerReport()
        {
            DataTable data = _dbHelper.ExecuteDataTable("SP_GetLedgerReport");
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
            return _dbHelper.ExecuteDataTable("SP_GetAllPayment",parameters);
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
            return _dbHelper.ExecuteDataTable("SP_GetAllReciept",parameters);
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
                obj.State = dt.Rows[0]["state"].ToString();
                obj.GstNumber = dt.Rows[0]["gst_number"].ToString();
                obj.IsActive = Convert.ToBoolean(dt.Rows[0]["is_active"]);
            }
            return obj;
        }
        #endregion

        #region purchase invoice
        public long CreateVoucherMaster(Ip_PurchaseInvoice obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@invoicenumber", obj.InvoiceNumber),
                new SqlParameter("@vouchertypeid", obj.VoucherTypeId),
                new SqlParameter("@ledgerid", obj.LedgerId),
                new SqlParameter("@totalservicecharge", obj.TotalServiceCharge),
                new SqlParameter("@totalotherservicecharge", obj.TotalOtherServiceCharge),
                new SqlParameter("@totaldiscount", obj.TotalDiscount),
                new SqlParameter("@totalamount", obj.TotalAmount),
                new SqlParameter("@netamount", obj.NetAmount),
                new SqlParameter("@voucherdate", obj.VoucherDate),
                new SqlParameter("@userid", obj.UserId),
                new SqlParameter("@branchid", obj.BranchId),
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

        public long CreatePurchaseInvoiceDetails(Ip_PurchaseInvoiceDetails obj, long purchaseinvoicemasterid, int userid, long barcodePostingId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@purchaseinvoicemasterid",purchaseinvoicemasterid),
                new SqlParameter("@stockitemid", obj.StockItemId),
                new SqlParameter("@sizeid", obj.SizeId),
                new SqlParameter("@colorid", obj.ColorId),
                new SqlParameter("@barcodedetailsid", obj.BarcodeDetailsId),
                new SqlParameter("@rate", obj.PurchaseRate),
                new SqlParameter("@servicerate", obj.PurchaseRate),
                new SqlParameter("@otherservicerate", obj.PurchaseOtherServiceRate),
                new SqlParameter("@discount", obj.Discount),
                new SqlParameter("@totalamount", obj.TotalAmount),
                new SqlParameter("@netamount", obj.NetAmount),
                new SqlParameter("@userid",userid),
                new SqlParameter("@barcodepostingid", barcodePostingId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertPurchaseInvoiceDetails", parameters);
            return Convert.ToInt64(result);
        }

        public long CreateBarcodePosting(Ip_PurchaseInvoiceDetails obj, long VoucherMasterId, int UserId, int BranchId, int VoucherTypeId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@voucher_master_id",VoucherMasterId),
                new SqlParameter("@barcode_details_id", obj.BarcodeDetailsId),
                new SqlParameter("@branch_id",BranchId),
                new SqlParameter("@user_id",UserId),
                new SqlParameter("@voucher_type_id",VoucherTypeId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertBarcodePosting", parameters);
            return Convert.ToInt64(result);
        }
        public long CreateBarcodeDetails(Ip_PurchaseInvoiceDetails obj, int UserId, int BranchId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@barcode", obj.Barcode),
                new SqlParameter("@stock_item_id", obj.StockItemId),
                new SqlParameter("@size_id", obj.SizeId),
                new SqlParameter("@color_id", obj.ColorId),
                new SqlParameter("@purchase_rate", obj.PurchaseRate),
                new SqlParameter("@purchase_service_rate", obj.PurchaseServiceRate),
                new SqlParameter("@purchase_other_service_rate", obj.PurchaseOtherServiceRate),
                new SqlParameter("@purchase_discount", obj.PurchaseDiscount),
                new SqlParameter("@selling_rate", obj.SellingRate),
                new SqlParameter("@selling_service_rate", obj.SellingServiceRate),
                new SqlParameter("@selling_other_service_rate", obj.SellingOtherServiceRate),
                new SqlParameter("@user_id",UserId),
                new SqlParameter("@branch_id",BranchId),
            };
            object? result = _dbHelper.ExecuteScalar("SP_InsertBarcodeDetails", parameters);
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
                new SqlParameter("@total_service_charge", obj.TotalServiceCharge),
                new SqlParameter("@total_other_service_charge", obj.TotalOtherServiceCharge),
                new SqlParameter("@total_discount", obj.TotalDiscount),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@net_amount", obj.NetAmount),
            };
            int rowsAffected = _dbHelper.ExecuteNonQuery("SP_UpdateVoucherMaster", parameters);
            return rowsAffected > 0;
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
                new SqlParameter("@sizeid", obj.SizeId),
                new SqlParameter("@colorid", obj.ColorId),
                new SqlParameter("@barcodedetailsid", obj.BarcodeDetailsId),
                new SqlParameter("@rate", obj.PurchaseRate),
                new SqlParameter("@servicerate", obj.PurchaseServiceRate),
                new SqlParameter("@otherservicerate", obj.PurchaseOtherServiceRate),
                new SqlParameter("@discount", obj.Discount),
                new SqlParameter("@totalamount", obj.TotalAmount),
                new SqlParameter("@netamount", obj.NetAmount),
            };

            object? result = _dbHelper.ExecuteScalar("SP_UpdatePurchaseInvoiceDetails", parameters);

            return Convert.ToInt32(result) > 0;
        }
        public bool UpdateBarcodeDetails(Ip_PurchaseInvoiceDetails model)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", model.BarcodeDetailsId),
                new SqlParameter("@stock_item_id", model.StockItemId),
                new SqlParameter("@size_id", model.SizeId),
                new SqlParameter("@color_id", model.ColorId),
                new SqlParameter("@purchase_rate", model.PurchaseRate),
                new SqlParameter("@purchase_service_rate", model.PurchaseServiceRate),
                new SqlParameter("@purchase_other_service_rate", model.PurchaseOtherServiceRate),
                new SqlParameter("@purchase_discount", model.PurchaseDiscount),
                new SqlParameter("@selling_rate", model.SellingRate),
                new SqlParameter("@selling_service_rate", model.SellingServiceRate),
                new SqlParameter("@selling_other_service_rate", model.SellingOtherServiceRate),
            };
            object? result = _dbHelper.ExecuteScalar("SP_UpdateBarcodeDetails", parameters);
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
                obj.ServiceAccountLedgerId = Convert.ToInt32(dt.Rows[0]["service_account_ledger_id"]);
                obj.DiscountLedgerId = Convert.ToInt32(dt.Rows[0]["discount_ledger_id"]);
                obj.RoundOffLedgerId = Convert.ToInt32(dt.Rows[0]["roundOff_ledger_id"]);
                obj.OtherServiceAccountLedgerId = Convert.ToInt32(dt.Rows[0]["other_service_accountledger_id"]);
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
                obj.TotalServiceCharge = Convert.ToDecimal(dt.Rows[0]["TotalServiceCharge"]);
                obj.TotalOtherServiceCharge = Convert.ToDecimal(dt.Rows[0]["TotalOtherServiceCharge"]);
                obj.TotalDiscount = Convert.ToDecimal(dt.Rows[0]["TotalDiscount"]);
                obj.TotalAmount = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]);
                obj.NetAmount = Convert.ToDecimal(dt.Rows[0]["NetAmount"]);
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
                    objpi.SizeId = Convert.ToInt32(row["SizeId"]);
                    objpi.ColorId = Convert.ToInt32(row["ColorId"]);
                    objpi.BarcodeDetailsId = Convert.ToInt64(row["BarcodeDetailsId"]);
                    objpi.Discount = Convert.ToDecimal(row["Discount"]);
                    objpi.TotalAmount = Convert.ToDecimal(row["TotalAmount"]);
                    objpi.NetAmount = Convert.ToDecimal(row["NetAmount"]);
                    objpi.Barcode = Convert.ToString(row["Barcode"]);
                    objpi.PurchaseRate = Convert.ToDecimal(row["PurchaseRate"]);
                    objpi.PurchaseServiceRate = Convert.ToDecimal(row["PurchaseServiceRate"]);
                    objpi.PurchaseOtherServiceRate = Convert.ToDecimal(row["PurchaseOtherServiceRate"]);
                    objpi.PurchaseDiscount = Convert.ToDecimal(row["PurchaseDiscount"]);
                    objpi.SellingRate = Convert.ToDecimal(row["SellingRate"]);
                    objpi.SellingServiceRate = Convert.ToDecimal(row["SellingServiceRate"]);
                    objpi.SellingOtherServiceRate = Convert.ToDecimal(row["SellingOtherServiceRate"]);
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
                obj.BarcodePostingId = Convert.ToInt64(row["barcode_posting_id"]);
                obj.BarcodeDetailsId = Convert.ToInt64(row["barcode_details_id"]);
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

        public long CreateSalesInvoiceDetails(Ip_SalesInvoiceDetails obj, long salesInvoiceMasterId, int userId, long barcodePostingId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_invoice_master_id", salesInvoiceMasterId),
                new SqlParameter("@stock_item_id", obj.StockItemId),
                new SqlParameter("@size_id", obj.SizeId),
                new SqlParameter("@color_id", obj.ColorId),
                new SqlParameter("@barcode_details_id", obj.BarcodeDetailsId),
                new SqlParameter("@rate", obj.Rate),
                new SqlParameter("@service_rate", obj.ServiceRate),
                new SqlParameter("@other_service_rate", obj.OtherServiceRate),
                new SqlParameter("@discount", obj.Discount),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@net_amount", obj.NetAmount),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@row_date", DateTime.Now),
                new SqlParameter("@barcode_posting_id", barcodePostingId)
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
                TotalServiceCharge = Convert.ToDecimal(first["total_service_charge"]),
                TotalOtherServiceCharge = Convert.ToDecimal(first["total_other_service_charge"]),
                TotalDiscount = Convert.ToDecimal(first["total_discount"]),
                TotalAmount = Convert.ToDecimal(first["total_amount"]),
                NetAmount = Convert.ToDecimal(first["net_amount"])
            };

            foreach (DataRow row in data.Rows)
            {
                result.SalesInvoiceDetails.Add(new Ip_SalesInvoiceDetails
                {
                    SalesInvoiceDetailsId = Convert.ToInt64(row["sales_invoice_details_id"]),
                    StockItemId = Convert.ToInt32(row["stock_item_id"]),
                    SizeId = Convert.ToInt32(row["size_id"]),
                    ColorId = Convert.ToInt32(row["color_id"]),
                    BarcodeDetailsId = Convert.ToInt64(row["barcode_details_id"]),
                    Rate = Convert.ToDecimal(row["rate"]),
                    ServiceRate = Convert.ToDecimal(row["service_rate"]),
                    OtherServiceRate = Convert.ToDecimal(row["other_service_rate"]),
                    Discount = Convert.ToDecimal(row["discount"]),
                    TotalAmount = Convert.ToDecimal(row["detail_total_amount"]),
                    NetAmount = Convert.ToDecimal(row["detail_net_amount"]),
                    Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    Size = Convert.ToString(row["size"]) ?? string.Empty,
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
                new SqlParameter("@voucher_master_id", obj.VoucherMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
                new SqlParameter("@total_service_charge", obj.TotalServiceCharge),
                new SqlParameter("@total_other_service_charge", obj.TotalOtherServiceCharge),
                new SqlParameter("@total_discount", obj.TotalDiscount),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@net_amount", obj.NetAmount),
                new SqlParameter("@user_id", obj.UserId),
                new SqlParameter("@row_date", obj.VoucherDate)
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
                new SqlParameter("@service_rate", obj.ServiceRate),
                new SqlParameter("@other_service_rate", obj.OtherServiceRate),
                new SqlParameter("@discount", obj.Discount),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@net_amount", obj.NetAmount),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@row_date", DateTime.Now)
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
                    Id = Convert.ToInt64(row["id"]),
                    BarcodePostingId = Convert.ToInt64(row["barcode_posting_id"])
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
        public Ip_SalesReturnLookup GetSalesInvoiceForReturn(string invoiceNumber)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@invoice_number", invoiceNumber)
            };

            DataTable data = _dbHelper.ExecuteDataTable("SP_GetSalesInvoiceForReturn", parameters);
            if (data.Rows.Count == 0)
                return null;

            var result = new Ip_SalesReturnLookup
            {
                InvoiceNumber = Convert.ToString(data.Rows[0]["invoice_number"]) ?? string.Empty,
                SalesInvoiceMasterId = Convert.ToInt64(data.Rows[0]["sales_invoice_master_id"]),
                LedgerId = Convert.ToInt32(data.Rows[0]["ledger_id"])
            };

            foreach (DataRow row in data.Rows)
            {
                result.Details.Add(new Ip_SalesReturnDetails
                {
                    StockItemId = Convert.ToInt32(row["stock_item_id"]),
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    SizeId = Convert.ToInt32(row["size_id"]),
                    SizeName = Convert.ToString(row["size_name"]) ?? string.Empty,
                    ColorId = Convert.ToInt32(row["color_id"]),
                    ColorName = Convert.ToString(row["color_name"]) ?? string.Empty,
                    BarcodeDetailsId = Convert.ToInt64(row["barcode_details_id"]),
                    Rate = Convert.ToDecimal(row["rate"]),
                    ServiceRate = Convert.ToDecimal(row["service_rate"]),
                    OtherServiceRate = Convert.ToDecimal(row["other_service_rate"]),
                    Discount = Convert.ToDecimal(row["discount"]),
                    TotalAmount = Convert.ToDecimal(row["total_amount"]),
                    NetAmount = Convert.ToDecimal(row["net_amount"])
                });
            }

            return result;
        }

        public long CreateSalesReturnMaster(Ip_SalesReturn obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@voucher_master_id", obj.VoucherMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
                new SqlParameter("@user_id", obj.UserId),
                new SqlParameter("@branch_id", obj.BranchId),
                new SqlParameter("@row_date", obj.VoucherDate)
            };

            object? result = _dbHelper.ExecuteScalar("SP_InsertSalesReturnMaster", parameters);
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt64(result);
        }

        public long CreateSalesReturnDetails(Ip_SalesReturnDetails obj, long salesReturnMasterId, int userId, long barcodePostingId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_return_master_id", salesReturnMasterId),
                new SqlParameter("@stock_item_id", obj.StockItemId),
                new SqlParameter("@size_id", obj.SizeId),
                new SqlParameter("@color_id", obj.ColorId),
                new SqlParameter("@barcode_details_id", obj.BarcodeDetailsId),
                new SqlParameter("@rate", obj.Rate),
                new SqlParameter("@service_rate", obj.ServiceRate),
                new SqlParameter("@other_service_rate", obj.OtherServiceRate),
                new SqlParameter("@discount", obj.Discount),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@net_amount", obj.NetAmount),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@row_date", DateTime.Now),
                new SqlParameter("@barcode_posting_id", barcodePostingId),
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
                TotalServiceCharge = Convert.ToDecimal(first["total_service_charge"]),
                TotalOtherServiceCharge = Convert.ToDecimal(first["total_other_service_charge"]),
                TotalDiscount = Convert.ToDecimal(first["total_discount"]),
                TotalAmount = Convert.ToDecimal(first["total_amount"]),
                NetAmount = Convert.ToDecimal(first["net_amount"])
            };

            foreach (DataRow row in data.Rows)
            {
                result.SalesReturnDetails.Add(new Ip_SalesReturnDetails
                {
                    SalesReturnDetailsId = Convert.ToInt64(row["sales_return_details_id"]),
                    StockItemId = Convert.ToInt32(row["stock_item_id"]),
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    SizeId = Convert.ToInt32(row["size_id"]),
                    SizeName = Convert.ToString(row["size_name"]) ?? string.Empty,
                    ColorId = Convert.ToInt32(row["color_id"]),
                    ColorName = Convert.ToString(row["color_name"]) ?? string.Empty,
                    BarcodeDetailsId = Convert.ToInt64(row["barcode_details_id"]),
                    Rate = Convert.ToDecimal(row["rate"]),
                    ServiceRate = Convert.ToDecimal(row["service_rate"]),
                    OtherServiceRate = Convert.ToDecimal(row["other_service_rate"]),
                    Discount = Convert.ToDecimal(row["discount"]),
                    TotalAmount = Convert.ToDecimal(row["detail_total_amount"]),
                    NetAmount = Convert.ToDecimal(row["detail_net_amount"])
                });
            }

            return result;
        }

        public bool UpdateSalesReturnMaster(Ip_SalesReturn obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@sales_return_master_id", obj.SalesReturnMasterId),
                new SqlParameter("@voucher_master_id", obj.VoucherMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
                new SqlParameter("@total_service_charge", obj.TotalServiceCharge),
                new SqlParameter("@total_other_service_charge", obj.TotalOtherServiceCharge),
                new SqlParameter("@total_discount", obj.TotalDiscount),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@net_amount", obj.NetAmount),
                new SqlParameter("@user_id", obj.UserId),
                new SqlParameter("@row_date", obj.VoucherDate)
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
                new SqlParameter("@service_rate", obj.ServiceRate),
                new SqlParameter("@other_service_rate", obj.OtherServiceRate),
                new SqlParameter("@discount", obj.Discount),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@net_amount", obj.NetAmount),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@row_date", DateTime.Now)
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
                    Id = Convert.ToInt64(row["id"]),
                    BarcodePostingId = Convert.ToInt64(row["barcode_posting_id"])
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

        public Ip_BarcodeLookup GetBarcodeLookupForSalesReturn(string barcode)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@barcode", barcode)
            };

            DataTable data = _dbHelper.ExecuteDataTable("SP_GetBarcodeForSalesReturn", parameters);
            if (data.Rows.Count == 0)
                return null;

            DataRow row = data.Rows[0];
            return new Ip_BarcodeLookup
            {
                BarcodeDetailsId = Convert.ToInt64(row["barcode_details_id"]),
                Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                StockItemId = Convert.ToInt32(row["stock_item_id"]),
                StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                SizeId = Convert.ToInt32(row["size_id"]),
                SizeName = Convert.ToString(row["size_name"]) ?? string.Empty,
                ColorId = Convert.ToInt32(row["color_id"]),
                ColorName = Convert.ToString(row["color_name"]) ?? string.Empty,
                SellingRate = row["selling_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_rate"]),
                SellingServiceRate = row["selling_service_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_service_rate"]),
                SellingOtherServiceRate = row["selling_other_service_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_other_service_rate"]),
                SellingDiscount = row["discount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["discount"]),
                LedgerId = row["ledger_id"] == DBNull.Value ? 0 : Convert.ToInt32(row["ledger_id"]),
                LedgerName = Convert.ToString(row["ledger_name"]) ?? string.Empty
            };
        }
        #endregion

        #region Purchase return
        public Ip_BarcodeLookup GetBarcodeLookupForPurchaseReturn(string barcode)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@barcode", barcode)
            };

            DataTable data = _dbHelper.ExecuteDataTable("SP_GetBarcodeForPurchaseReturn", parameters);
            if (data.Rows.Count == 0)
                return null;

            DataRow row = data.Rows[0];
            return new Ip_BarcodeLookup
            {
                BarcodeDetailsId = Convert.ToInt64(row["barcode_details_id"]),
                Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                StockItemId = Convert.ToInt32(row["stock_item_id"]),
                StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                SizeId = Convert.ToInt32(row["size_id"]),
                SizeName = Convert.ToString(row["size_name"]) ?? string.Empty,
                ColorId = Convert.ToInt32(row["color_id"]),
                ColorName = Convert.ToString(row["color_name"]) ?? string.Empty,
                SellingRate = row["selling_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_rate"]),
                SellingServiceRate = row["selling_service_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_service_rate"]),
                SellingOtherServiceRate = row["selling_other_service_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_other_service_rate"]),
                SellingDiscount = row["selling_discount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_discount"])
            };
        }

        public Ip_PurchaseReturnLookup GetPurchaseInvoiceForReturn(string invoiceNumber)
        {
            SqlParameter[] parameters = { new SqlParameter("@invoice_number", invoiceNumber) };
            DataTable data = _dbHelper.ExecuteDataTable("SP_GetPurchaseInvoiceForReturn", parameters);
            if (data.Rows.Count == 0)
                return null;

            var result = new Ip_PurchaseReturnLookup
            {
                InvoiceNumber = Convert.ToString(data.Rows[0]["invoice_number"]) ?? string.Empty,
                PurchaseInvoiceMasterId = Convert.ToInt64(data.Rows[0]["purchase_invoice_master_id"]),
                LedgerId = Convert.ToInt32(data.Rows[0]["ledger_id"])
            };

            foreach (DataRow row in data.Rows)
            {
                result.Details.Add(new Ip_PurchaseReturnDetails
                {
                    StockItemId = Convert.ToInt32(row["stock_item_id"]),
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    SizeId = Convert.ToInt32(row["size_id"]),
                    SizeName = Convert.ToString(row["size_name"]) ?? string.Empty,
                    ColorId = Convert.ToInt32(row["color_id"]),
                    ColorName = Convert.ToString(row["color_name"]) ?? string.Empty,
                    BarcodeDetailsId = Convert.ToInt64(row["barcode_details_id"]),
                    Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                    Rate = Convert.ToDecimal(row["rate"]),
                    ServiceRate = Convert.ToDecimal(row["service_rate"]),
                    OtherServiceRate = Convert.ToDecimal(row["other_service_rate"]),
                    Discount = Convert.ToDecimal(row["discount"]),
                    TotalAmount = Convert.ToDecimal(row["total_amount"]),
                    NetAmount = Convert.ToDecimal(row["net_amount"])
                });
            }
            return result;
        }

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

        public long CreatePurchaseReturnDetails(Ip_PurchaseReturnDetails obj, long purchaseReturnMasterId, int userId, long barcodePostingId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@purchase_return_master_id", purchaseReturnMasterId),
                new SqlParameter("@stock_item_id", obj.StockItemId),
                new SqlParameter("@size_id", obj.SizeId),
                new SqlParameter("@color_id", obj.ColorId),
                new SqlParameter("@barcode_details_id", obj.BarcodeDetailsId),
                new SqlParameter("@rate", obj.Rate),
                new SqlParameter("@service_rate", obj.ServiceRate),
                new SqlParameter("@other_service_rate", obj.OtherServiceRate),
                new SqlParameter("@discount", obj.Discount),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@net_amount", obj.NetAmount),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@row_date", DateTime.Now),
                new SqlParameter("@barcode_posting_id", barcodePostingId),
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
                TotalServiceCharge = Convert.ToDecimal(first["total_service_charge"]),
                TotalOtherServiceCharge = Convert.ToDecimal(first["total_other_service_charge"]),
                TotalDiscount = Convert.ToDecimal(first["total_discount"]),
                TotalAmount = Convert.ToDecimal(first["total_amount"]),
                NetAmount = Convert.ToDecimal(first["net_amount"]),
                LedgerName = Convert.ToString(first["ledger_name"]),
            };

            foreach (DataRow row in data.Rows)
            {
                result.PurchaseReturnDetails.Add(new Ip_PurchaseReturnDetails
                {
                    PurchaseReturnDetailsId = Convert.ToInt64(row["purchase_return_details_id"]),
                    StockItemId = Convert.ToInt32(row["stock_item_id"]),
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    SizeId = Convert.ToInt32(row["size_id"]),
                    SizeName = Convert.ToString(row["size_name"]) ?? string.Empty,
                    ColorId = Convert.ToInt32(row["color_id"]),
                    ColorName = Convert.ToString(row["color_name"]) ?? string.Empty,
                    BarcodeDetailsId = Convert.ToInt64(row["barcode_details_id"]),
                    Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                    Rate = Convert.ToDecimal(row["rate"]),
                    ServiceRate = Convert.ToDecimal(row["service_rate"]),
                    OtherServiceRate = Convert.ToDecimal(row["other_service_rate"]),
                    Discount = Convert.ToDecimal(row["discount"]),
                    TotalAmount = Convert.ToDecimal(row["detail_total_amount"]),
                    NetAmount = Convert.ToDecimal(row["detail_net_amount"])
                });
            }
            return result;
        }

        public bool UpdatePurchaseReturnMaster(Ip_PurchaseReturn obj)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@purchase_return_master_id", obj.PurchaseReturnMasterId),
                new SqlParameter("@voucher_master_id", obj.VoucherMasterId),
                new SqlParameter("@ledger_id", obj.LedgerId),
                new SqlParameter("@total_service_charge", obj.TotalServiceCharge),
                new SqlParameter("@total_other_service_charge", obj.TotalOtherServiceCharge),
                new SqlParameter("@total_discount", obj.TotalDiscount),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@net_amount", obj.NetAmount),
                new SqlParameter("@user_id", obj.UserId),
                new SqlParameter("@row_date", obj.VoucherDate)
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
                new SqlParameter("@service_rate", obj.ServiceRate),
                new SqlParameter("@other_service_rate", obj.OtherServiceRate),
                new SqlParameter("@discount", obj.Discount),
                new SqlParameter("@total_amount", obj.TotalAmount),
                new SqlParameter("@net_amount", obj.NetAmount),
                new SqlParameter("@user_id", userId),
                new SqlParameter("@row_date", DateTime.Now)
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
                    Id = Convert.ToInt64(row["id"]),
                    BarcodePostingId = Convert.ToInt64(row["barcode_posting_id"])
                });
            }
            return ids;
        }
        public List<long> GetBarcodePostingIds(long masterId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@masterId", masterId)
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_BarcodePostingGetIdsByMasterId", parameters);
            List<long> ids = new List<long>();
            foreach (DataRow row in dt.Rows)
            {
                ids.Add(Convert.ToInt64(row["id"]));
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
        public void DeleteBarcodePosting(long id)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@Id", id)
            };
            _dbHelper.ExecuteDataTable("SP_BarcodePostingDelete", parameters);
        }
        #endregion

        #region barcodecheck
        public int GetBarcodeCount(long BarcodeDetailId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@id", BarcodeDetailId)
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_CheckBarcodeCount", parameters);

            if (dt == null || dt.Rows.Count == 0)
                return 0;
            return Convert.ToInt32(dt.Rows[0][0]);
        }
        public Ip_BarcodeLookup GetBarcodeLookup(string barcode)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@barcode", barcode)
            };

            DataTable data = _dbHelper.ExecuteDataTable("SP_GetBarcodeForSalesInvoice", parameters);
            if (data.Rows.Count == 0)
                return null;

            DataRow row = data.Rows[0];
            return new Ip_BarcodeLookup
            {
                BarcodeDetailsId = Convert.ToInt64(row["barcode_details_id"]),
                Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                StockItemId = Convert.ToInt32(row["stock_item_id"]),
                StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                SizeId = Convert.ToInt32(row["size_id"]),
                SizeName = Convert.ToString(row["size_name"]) ?? string.Empty,
                ColorId = Convert.ToInt32(row["color_id"]),
                ColorName = Convert.ToString(row["color_name"]) ?? string.Empty,
                SellingRate = row["selling_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_rate"]),
                SellingServiceRate = row["selling_service_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_service_rate"]),
                SellingOtherServiceRate = row["selling_other_service_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_other_service_rate"]),
                SellingDiscount = row["selling_discount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_discount"])
            };
        }
        #endregion

        #region BarcodeTrackingReport
        public List<Ip_BarcodeTrackingReport> GetBarcodeTrackingReport(string barcode)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@barcode", (object?)barcode ?? DBNull.Value)
            };

            DataTable dt = _dbHelper.ExecuteDataTable("usp_GetBarcodeTrackingReport", parameters);
            List<Ip_BarcodeTrackingReport> reportList = new List<Ip_BarcodeTrackingReport>();

            if (dt == null || dt.Rows.Count == 0)
                return reportList;

            int slNo = 1;
            foreach (DataRow row in dt.Rows)
            {
                reportList.Add(new Ip_BarcodeTrackingReport
                {
                    SlNo = slNo++,
                    Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                    InvoiceNumber = Convert.ToString(row["invoice_number"]) ?? string.Empty,
                    LedgerName = Convert.ToString(row["ledger_name"]) ?? string.Empty,
                    TransactionDate = row["transaction_date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["transaction_date"]),
                    CreatedUser = Convert.ToString(row["created_user"]) ?? string.Empty,
                    TotalAmount = row["total_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_amount"]),
                    ServiceAmount = row["service_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["service_amount"]),
                    OtherServiceCharge = row["other_service_charge"] == DBNull.Value ? 0 : Convert.ToDecimal(row["other_service_charge"]),
                    Discount = row["discount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["discount"]),
                    VoucherTypeName = Convert.ToString(row["voucher_type_name"]) ?? string.Empty
                });
            }

            return reportList;
        }

        public List<Ip_BarcodeTrackingReport> GetStockReport(int branchId, int companyId)
        {
            SqlParameter[] parameters =
           {
                new SqlParameter("@branchId", branchId),
                new SqlParameter("@companyId", companyId),
            };
            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetStockReport",parameters);
            List<Ip_BarcodeTrackingReport> reportList = new List<Ip_BarcodeTrackingReport>();

            if (dt == null || dt.Rows.Count == 0)
                return reportList;

            int slNo = 1;
            foreach (DataRow row in dt.Rows)
            {
                reportList.Add(new Ip_BarcodeTrackingReport
                {
                    SlNo = slNo++,
                    Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                    InvoiceNumber = Convert.ToString(row["invoice_number"]) ?? string.Empty,
                    LedgerName = Convert.ToString(row["ledger_name"]) ?? string.Empty,
                    TransactionDate = row["transaction_date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["transaction_date"]),
                    CreatedUser = Convert.ToString(row["created_user"]) ?? string.Empty,
                    TotalAmount = row["total_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_amount"]),
                    ServiceAmount = row["service_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["service_amount"]),
                    OtherServiceCharge = row["other_service_charge"] == DBNull.Value ? 0 : Convert.ToDecimal(row["other_service_charge"]),
                    VoucherTypeName = Convert.ToString(row["voucher_type_name"]) ?? string.Empty
                });
            }

            return reportList;
        }

        public List<Ip_OutwardReport> GetOutwardReport(DateTime fromDate, DateTime toDate, string invoiceNumber, int branchId, bool isAdmin, int companyId)
        {
            SqlParameter[] parameters =
            {
                new SqlParameter("@FromDate", fromDate.Date),
                new SqlParameter("@ToDate", toDate.Date),
                new SqlParameter("@InvoiceNo", string.IsNullOrWhiteSpace(invoiceNumber) ? DBNull.Value : invoiceNumber.Trim()),
                new SqlParameter("@BranchId", branchId),
                new SqlParameter("@IsAdmin", isAdmin),
                new SqlParameter("@CompanyId", companyId)
            };

            DataTable dt = _dbHelper.ExecuteDataTable("SP_GetOutwardReport", parameters);
            List<Ip_OutwardReport> reportList = new List<Ip_OutwardReport>();

            if (dt == null || dt.Rows.Count == 0)
                return reportList;

            int slNo = 1;
            foreach (DataRow row in dt.Rows)
            {
                reportList.Add(new Ip_OutwardReport
                {
                    SlNo = slNo++,
                    LastTransactionDate = row["last_transaction_date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(row["last_transaction_date"]),
                    LastInvoiceNumber = Convert.ToString(row["last_invoice_number"]) ?? string.Empty,
                    Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                    ItemName = Convert.ToString(row["item_name"]) ?? string.Empty,
                    SizeName = Convert.ToString(row["size_name"]) ?? string.Empty,
                    ColorName = Convert.ToString(row["color_name"]) ?? string.Empty,
                    PurchaseNetAmount = row["purchase_net_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["purchase_net_amount"]),
                    SellingNetAmount = row["selling_net_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["selling_net_amount"])
                });
            }

            return reportList;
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
                    NetAmount = row["net_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["net_amount"]),
                    ServiceCharge = row["total_service_charge"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_service_charge"]),
                    OtherServiceCharge = row["total_other_service_charge"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_other_service_charge"]),
                    Discount = row["total_discount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_discount"]),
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
                    Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    Rate = row["rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["rate"]),
                    ServiceRate = row["service_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["service_rate"]),
                    OtherServiceRate = row["other_service_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["other_service_rate"]),
                    Discount = row["discount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["discount"]),
                    TotalAmount = row["total_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_amount"]),
                    NetAmount = row["net_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["net_amount"])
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
                    NetAmount = row["net_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["net_amount"]),
                    ServiceCharge = row["total_service_charge"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_service_charge"]),
                    OtherServiceCharge = row["total_other_service_charge"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_other_service_charge"]),
                    Discount = row["total_discount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_discount"]),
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
                    Barcode = Convert.ToString(row["barcode"]) ?? string.Empty,
                    StockItemName = Convert.ToString(row["stock_item_name"]) ?? string.Empty,
                    Rate = row["rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["rate"]),
                    ServiceRate = row["service_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["service_rate"]),
                    OtherServiceRate = row["other_service_rate"] == DBNull.Value ? 0 : Convert.ToDecimal(row["other_service_rate"]),
                    Discount = row["discount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["discount"]),
                    TotalAmount = row["total_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["total_amount"]),
                    NetAmount = row["net_amount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["net_amount"])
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

    }
}