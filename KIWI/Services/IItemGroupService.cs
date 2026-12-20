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
        DataTable GetAllBranch();
        Ip_Branch GetBranchById(int id);
        #endregion

        #endregion

        #region ItemGroup
        DataTable GetAll();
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
        DataTable GetAllSizes(int branchId, int companyId);
        int CreateSize(Ip_Size model);
        Ip_Size GetSizeById(int id);
        int UpdateSize(Ip_Size model);
        int DeleteSize(int id);

        DataTable GetAllColors(int branchId, int companyId);
        int CreateColor(Ip_Color model);
        Ip_Color GetColorById(int id);
        int UpdateColor(Ip_Color model);
        int DeleteColor(int id);

        DataTable GetAllDesignStyles();
        int CreateDesignStyle(Ip_DesignStyle model);
        Ip_DesignStyle GetDesignStyleById(int id);
        int UpdateDesignStyle(Ip_DesignStyle model);
        int DeleteDesignStyle(int id);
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
        int UpdateLedger(Ip_Ledger model);
        int DeleteLedger(int id);
        DataTable GetAllLedger(int branchId, int companyId,string ledgerType);
        List<Ip_LedgerReport> GetLedgerReport();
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
        long CreateVoucherMaster(Ip_PurchaseInvoice obj);
        long CreatePurchaseInvoiceMaster(Ip_PurchaseInvoice obj);
        long CreatePurchaseInvoiceDetails(Ip_PurchaseInvoiceDetails obj, long purchaseinvoicemasterid, int userid, long barcodePostingId);
        long CreateBarcodePosting(Ip_PurchaseInvoiceDetails obj, long VoucherMasterId, int UserId, int BranchId, int VoucherTypeId);
        long CreateBarcodeDetails(Ip_PurchaseInvoiceDetails obj, int UserId, int BranchId);
        long CreateAccountLedgerPosting(Ip_FinanceEntry obj);
        bool UpdateVoucherMaster(Ip_PurchaseInvoice obj);
        bool UpdatePurchaseInvoiceMaster(Ip_PurchaseInvoice obj);
        bool UpdatePurchaseInvoiceDetails(Ip_PurchaseInvoiceDetails obj);
        bool UpdateBarcodeDetails(Ip_PurchaseInvoiceDetails model);
        DataTable GetAllPurchaseInvoice(IP_PurchaseInvoiceFilterModel model);
        string GenerateInvoiceNumber(int branchId, string prefix);
        string GeneratePaymentInvoiceNumber(int branchId, string prefix);
        string GenerateReceiptInvoiceNumber(int branchId, string prefix);
        SRVC_GetVoucherTypeLedgers_Model GetVoucherTypeLedgersById(int id);
        Ip_PurchaseInvoice GetPurchaseInvoiceDetails(long vouchermaster);
        void DeleteAccountLedgerPosting(long vouchermaster);
        int GetBarcodeCount(long barcodedetailid);
        Ip_BarcodeLookup GetBarcodeLookup(string barcode);
        List<CommonBarcodePostingIdModel> GetPurchaseInvoiceDetailIds(long masterId);
        void DeletePurchaseInvoiceDetails(long id);
        void DeleteBarcodeDetails(long id);

        #endregion

        #region SalesInvoice
        long CreateSalesInvoiceMaster(Ip_SalesInvoice obj);
        long CreateSalesInvoiceDetails(Ip_SalesInvoiceDetails obj, long salesInvoiceMasterId, int userId, long barcodePostingId);
        DataTable GetAllSalesInvoice(IP_SalesInvoiceFilterModel model);
        Ip_SalesInvoice GetSalesInvoiceDetails(long salesInvoiceMasterId);
        bool UpdateSalesInvoiceMaster(Ip_SalesInvoice obj);
        bool UpdateSalesInvoiceDetails(Ip_SalesInvoiceDetails obj, int userId);
        List<CommonBarcodePostingIdModel> GetSalesInvoiceDetailIds(long masterId);
        List<long> GetBarcodePostingIds(long masterId);
        void DeleteSalesInvoiceDetails(long id);
        int DeleteSalesInvoice(long salesInvoiceMasterId, int branchId);

        #endregion

        #region SalesReturn
        Ip_SalesReturnLookup GetSalesInvoiceForReturn(string invoiceNumber);
        long CreateSalesReturnMaster(Ip_SalesReturn obj);
        long CreateSalesReturnDetails(Ip_SalesReturnDetails obj, long salesReturnMasterId, int userId, long barcodePostingId);
        DataTable GetAllSalesReturn(IP_SalesReturnFilterModel model);
        Ip_SalesReturn GetSalesReturnById(long salesReturnMasterId);
        bool UpdateSalesReturnMaster(Ip_SalesReturn obj);
        bool UpdateSalesReturnDetails(Ip_SalesReturnDetails obj, int userId);
        List<CommonBarcodePostingIdModel> GetSalesReturnDetailIds(long masterId);
        void DeleteSalesReturnDetails(long id);
        Ip_BarcodeLookup GetBarcodeLookupForSalesReturn(string barcode);

        #endregion

        #region PurchaseReturn
        Ip_PurchaseReturnLookup GetPurchaseInvoiceForReturn(string invoiceNumber);
        long CreatePurchaseReturnMaster(Ip_PurchaseReturn obj);
        long CreatePurchaseReturnDetails(Ip_PurchaseReturnDetails obj, long purchaseReturnMasterId, int userId, long barcodePostingId);
        DataTable GetAllPurchaseReturn(IP_SalesReturnFilterModel model);
        Ip_PurchaseReturn GetPurchaseReturnById(long purchaseReturnMasterId);
        bool UpdatePurchaseReturnMaster(Ip_PurchaseReturn obj);
        bool UpdatePurchaseReturnDetails(Ip_PurchaseReturnDetails obj, int userId);
        List<CommonBarcodePostingIdModel> GetPurchaseReturnDetailIds(long masterId);
        void DeletePurchaseReturnDetails(long id);
        void DeleteBarcodePosting(long id);
        Ip_BarcodeLookup GetBarcodeLookupForPurchaseReturn(string barcode);


        #endregion

        #region BarcodeTrackingReport
        List<Ip_BarcodeTrackingReport> GetBarcodeTrackingReport(string barcode);
        List<Ip_BarcodeTrackingReport> GetStockReport(int branchId, int companyId);
        List<Ip_OutwardReport> GetOutwardReport(DateTime fromDate, DateTime toDate, string invoiceNumber, int branchId, bool isAdmin, int companyId);
        #endregion

        #region SalesReport
        List<Ip_SalesSummaryReport> GetSalesSummaryReport(DateTime fromDate, DateTime toDate, int branchId, int companyId);
        List<Ip_SalesInvoiceDetailReport> GetSalesInvoiceDetailsReport(long salesInvoiceMasterId);
        #endregion

        #region PurchaseReport
        List<Ip_PurchaseSummaryReport> GetPurchaseSummaryReport(DateTime fromDate, DateTime toDate, int branchId, int companyId);
        List<Ip_PurchaseInvoiceDetailReport> GetPurchaseInvoiceDetailsReport(long purchaseInvoiceMasterId);
        #endregion

    }
}