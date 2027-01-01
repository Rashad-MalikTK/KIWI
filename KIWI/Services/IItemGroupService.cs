using Microsoft.Data.SqlClient;
using KIWI.Models.IpModels;
using System.ComponentModel.Design;
using System.Data;
using static KIWI.Models.IpModels.Common;
using static KIWI.Services.ItemGroupService;

namespace KIWI.Services
{
    public interface IItemGroupService
    {
        #region User
        int InsertUser(Ip_Register model);
        (int UserId, string PasswordHash) ValidateUser(string username);
        UserSession GetUserById(int userId);
        List<Ip_UserCredentialUser> GetCredentialUsers();
        List<Ip_CredentialCategory> GetCredentialCategories();
        List<Ip_CredentialFunction> GetCredentialFunctions(string category);
        List<int> GetUserCredentialIds(int userId);
        bool SaveUserCredentials(int userId, string credentialFormIds);
        List<Ip_UserPermission> GetUserPermissions(int userId);
        #endregion

        #region Branch

        #region Branch
        int CreateBranch(Ip_Branch model);
        int UpdateBranch(Ip_Branch model);
        int DeleteBranch(int id);
        DataTable GetAllBranch(int companyId);
        Ip_Branch GetBranchById(int id);
        #endregion

        #endregion

        #region ItemGroup
        DataTable GetAll(int CompanyId, int BranchId);
        DataTable GetAllStockItem(int branchId, int companyId);

        DataTable GetById(int id);

        int Create(Ip_ItemGroup model);
        int CreateStock(Ip_ItemStock model);
        Ip_ItemStock GetStockItemById(int id);
        int UpdateStock(Ip_ItemStock model);

        int Update(Ip_ItemGroup model);

        int Delete(int id);

        #endregion

        #region Inventory attributes

        DataTable GetAllColors(int branchId, int companyId);
        int CreateColor(Ip_Color model);
        Ip_Color GetColorById(int id);
        int UpdateColor(Ip_Color model);
        int DeleteColor(int id);
        #endregion

        #region AccountGroup
        int CreateAccountGroup(Ip_AccountGroup model);
        int UpdateAccountGroup(Ip_AccountGroup model);
        int DeleteAccountGroup(int id);
        DataTable GetAllAccountGroup(int branchId, int companyId);
        Ip_AccountGroup GetAccountGroupById(int id);
        #endregion

        #region VoucherType
        int CreateVouchertype(Ip_VoucherType model);
        int UpdateVouchertype(Ip_VoucherType model);
        int DeleteVouchertype(int id);
        DataTable GetAllVoucherType(int branchId, int companyId,int vouchertypemasterid);
        SRVC_GetVoucherType_Model GetVouchertypeById(int id);
        DataTable GetSalesAccountLedgers();
        DataTable GetServiceAccountLedgers();
        DataTable GetOtherServiceAccountLedgers();
        DataTable GetDiscountAccountLedgers();
        DataTable GetRoundOffAccountLedgers();
        Ip_VoucherType GetVoucherTypeById(int id);
        int UpdateVoucherType(Ip_VoucherType model);
        int DeleteVoucherType(int id);
        #endregion


        #region DutiesandTaxes
        int CreateDutiesAndTaxes(Ip_DutiesAndTaxes model);
        int UpdateDutiesAndTaxes(Ip_DutiesAndTaxes model);
        int DeleteDutiesAndTaxes(int id);
        DataTable GetAllDutiesAndTaxes();
        SRVC_GetDutiesAndTaxes_Model GetDutiesAndTaxesById(int id);
        #endregion

        #region Ledger
        int CreateLedger(Ip_Ledger model);
        int CreatePartialLedger(SRVC_PartialLedgerCreate_Model model);
        string GenerateLedgerCode();
        int UpdateLedger(Ip_Ledger model);
        int DeleteLedger(int id);
        DataTable GetAllLedger(int branchId, int companyId,int accountgroupmasterid);
        List<Ip_LedgerReport> GetLedgerReport(int ledgerId, int branchId, int companyId);
        List<Ip_LedgerDetailedReport> GetLedgerDetailedReport(int ledgerId, int branchId,int companyId);
        Ip_ProfitLossReport GetProfitLossReport(DateTime fromDate, DateTime toDate, int branchId, int companyId);
        long CreatePayment(Ip_Payment model, int userId, int branchId);
        DataTable GetAllPayments(IP_PurchaseInvoiceFilterModel model);
        Ip_Payment GetPaymentById(long id);
        bool UpdatePayment(Ip_Payment model, int userId, int branchId);
        long CreateReceipt(Ip_Receipt model, int userId, int branchId);
        DataTable GetAllReceipts(IP_PurchaseInvoiceFilterModel model);
        Ip_Receipt GetReceiptById(long id);
        bool UpdateReceipt(Ip_Receipt model, int userId, int branchId);
        SRVC_getLedgerById_Model GetLedgerById(int id);
        #endregion

        #region PurchaseInvoice
        DataTable GetAllDamageInvoices(Ip_DamageInvoiceFilterModel model);
        Ip_DamageInvoice GetDamageInvoiceById(long damageMasterId);
        long CreateDamageMaster(Ip_DamageInvoice model);
        long CreateDamageDetail(Ip_DamageInvoiceDetail model, long damageMasterId, int userId);
        int UpdateDamageDetail(Ip_DamageInvoiceDetail model, int userId);
        int DeleteDamageDetail(long detailId);
        int DeleteDamageInvoice(long damageMasterId, int branchId);

        long CreateVoucherMaster(Ip_PurchaseInvoice obj);
        long CreatePurchaseInvoiceMaster(Ip_PurchaseInvoice obj);
        long CreatePurchaseInvoiceDetails(Ip_PurchaseInvoiceDetails obj, long purchaseinvoicemasterid, int userid);
        long CreateAccountLedgerPosting(Ip_FinanceEntry obj);
        bool UpdateVoucherMaster(Ip_PurchaseInvoice obj);
        bool UpdatePurchaseInvoiceMaster(Ip_PurchaseInvoice obj);
        bool UpdatePurchaseInvoiceDetails(Ip_PurchaseInvoiceDetails obj);
        DataTable GetAllPurchaseInvoice(IP_PurchaseInvoiceFilterModel model);
        string GenerateInvoiceNumber(int branchId, string prefix);
        string GeneratePaymentInvoiceNumber(int branchId, string prefix);
        string GenerateReceiptInvoiceNumber(int branchId, string prefix);
        SRVC_GetVoucherTypeLedgers_Model GetVoucherTypeLedgersById(int id);
        Ip_PurchaseInvoice GetPurchaseInvoiceDetails(long vouchermaster);
        void DeleteAccountLedgerPosting(long vouchermaster);
        List<CommonBarcodePostingIdModel> GetPurchaseInvoiceDetailIds(long masterId);
        void DeletePurchaseInvoiceDetails(long id);

        #endregion

        #region SalesInvoice
        long CreateSalesInvoiceMaster(Ip_SalesInvoice obj);
        long CreateSalesInvoiceDetails(Ip_SalesInvoiceDetails obj, long salesInvoiceMasterId, int userId);
        DataTable GetAllSalesInvoice(IP_SalesInvoiceFilterModel model);
        Ip_SalesInvoice GetSalesInvoiceDetails(long salesInvoiceMasterId);
        bool UpdateSalesInvoiceMaster(Ip_SalesInvoice obj);
        bool UpdateSalesInvoiceDetails(Ip_SalesInvoiceDetails obj, int userId);
        List<CommonBarcodePostingIdModel> GetSalesInvoiceDetailIds(long masterId);
        void DeleteSalesInvoiceDetails(long id);
        int DeleteSalesInvoice(long salesInvoiceMasterId, int branchId);

        #endregion

        #region SalesReturn
        long CreateSalesReturnMaster(Ip_SalesReturn obj);
        long CreateSalesReturnDetails(Ip_SalesReturnDetails obj, long salesReturnMasterId, int userId);
        DataTable GetAllSalesReturn(IP_SalesReturnFilterModel model);
        Ip_SalesReturn GetSalesReturnById(long salesReturnMasterId);
        bool UpdateSalesReturnMaster(Ip_SalesReturn obj);
        bool UpdateSalesReturnDetails(Ip_SalesReturnDetails obj, int userId);
        List<CommonBarcodePostingIdModel> GetSalesReturnDetailIds(long masterId);
        void DeleteSalesReturnDetails(long id);
        #endregion

        #region PurchaseReturn
        long CreatePurchaseReturnMaster(Ip_PurchaseReturn obj);
        long CreatePurchaseReturnDetails(Ip_PurchaseReturnDetails obj, long purchaseReturnMasterId, int userId);
        DataTable GetAllPurchaseReturn(IP_SalesReturnFilterModel model);
        Ip_PurchaseReturn GetPurchaseReturnById(long purchaseReturnMasterId);
        bool UpdatePurchaseReturnMaster(Ip_PurchaseReturn obj);
        bool UpdatePurchaseReturnDetails(Ip_PurchaseReturnDetails obj, int userId);
        List<CommonBarcodePostingIdModel> GetPurchaseReturnDetailIds(long masterId);
        void DeletePurchaseReturnDetails(long id);

        #endregion
       
        #region SalesReport
        List<Ip_SalesSummaryReport> GetSalesSummaryReport(DateTime fromDate, DateTime toDate, int branchId, int companyId);
        List<Ip_SalesInvoiceDetailReport> GetSalesInvoiceDetailsReport(long salesInvoiceMasterId);
        #endregion

        #region PurchaseReport
        List<Ip_PurchaseSummaryReport> GetPurchaseSummaryReport(DateTime fromDate, DateTime toDate, int branchId, int companyId);
        List<Ip_PurchaseInvoiceDetailReport> GetPurchaseInvoiceDetailsReport(long purchaseInvoiceMasterId);
        #endregion
        #region Stock report
        List<Ip_StockReport> GetStockReport(int branchId, int companyId);
        #endregion
    }
}