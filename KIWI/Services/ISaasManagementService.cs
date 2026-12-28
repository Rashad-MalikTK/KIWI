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
        int CreateSuperAdmin(TenantAdminModel model);
        int UpdateAdmin(TenantAdminEditModel model);
        DataTable GetUsers(int companyId);
        TenantUserEditModel? GetUser(int companyId, int userId);
        int UpdateUser(int companyId, TenantUserEditModel model);
        int CreateUser(TenantUserModel model);
        List<SalesInvoiceTemplateOption> GetSalesInvoiceTemplates();
        SalesInvoiceTemplateSettingsModel GetCompanySalesInvoiceTemplateSettings(int companyId);
        int SaveCompanySalesInvoiceTemplate(int companyId, int adminUserId, SalesInvoiceTemplateSettingsModel model);
        SalesInvoicePrintModel? GetSalesInvoicePrint(int companyId, long invoiceId);
    }
}
