using KIWI.Models;
using System.Data;

namespace KIWI.Services
{
    public interface ISaasManagementService
    {

        DataTable GetCompanies();
        CompanyModel? GetCompany(int companyId);
        int CreateCompany(CompanyModel model);
        int UpdateCompany(CompanyModel model);
        DataTable GetAdmins();
        TenantAdminEditModel? GetAdmin(int userId);
        int CreateAdmin(TenantAdminModel model);
        int UpdateAdmin(TenantAdminEditModel model);
        DataTable GetBranches(int companyId);
        int CreateBranch(int companyId, int userId, string name, string code, string address);
        int UpdateBranch(int companyId, TenantBranchModel model);
        DataTable GetUsers(int companyId);
        TenantUserEditModel? GetUser(int companyId, int userId);
        int UpdateUser(int companyId, TenantUserEditModel model);
        int GetCompanyUserLimit(int companyId);
        int CreateUser(TenantUserModel model);
        List<SalesInvoiceTemplateOption> GetSalesInvoiceTemplates();
        SalesInvoiceTemplateSettingsModel GetCompanySalesInvoiceTemplateSettings(int companyId);
        int SaveCompanySalesInvoiceTemplate(int companyId, int adminUserId, SalesInvoiceTemplateSettingsModel model);
        SalesInvoicePrintModel? GetSalesInvoicePrint(int companyId, long invoiceId);
    }
}
