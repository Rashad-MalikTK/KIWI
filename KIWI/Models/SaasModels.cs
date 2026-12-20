using System.ComponentModel.DataAnnotations;

namespace KIWI.Models
{
    public class PlanModel
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int NumberOfUsers { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }

        [Range(0, 100)]
        public decimal Discount { get; set; }

        [StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

    public class CompanyModel
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string CompanyName { get; set; } = string.Empty;

        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [StringLength(500)]
        public string LogoPath { get; set; } = string.Empty;

        public IFormFile? LogoFile { get; set; }

        [StringLength(50)]
        public string GstNumber { get; set; } = string.Empty;

        [StringLength(20)]
        public string Pincode { get; set; } = string.Empty;

        [StringLength(30)]
        public string MobileNumber { get; set; } = string.Empty;

        [EmailAddress, StringLength(254)]
        public string Mail { get; set; } = string.Empty;

        [Required, StringLength(128)]
        public string DbName { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Select an active plan.")]
        public int PlanId { get; set; }
    }

    public class TenantAdminModel
    {
        public int CompanyId { get; set; }

        [Required, StringLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(256), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [StringLength(20)]
        public string Pincode { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Mobile { get; set; } = string.Empty;
    }

    public class TenantAdminEditModel
    {
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string Username { get; set; } = string.Empty;

        [StringLength(256), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [StringLength(20)]
        public string Pincode { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Mobile { get; set; } = string.Empty;
    }

    public class TenantBranchModel
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Code { get; set; } = string.Empty;

        [StringLength(500)]
        public string Address { get; set; } = string.Empty;
    }

    public class TenantUserModel : TenantAdminModel
    {
        [Range(1, int.MaxValue)]
        public int BranchId { get; set; }

        [Phone, StringLength(30)]
        public string AlternateMobile { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Adhar { get; set; } = string.Empty;
    }

    public class TenantUserEditModel
    {
        public int UserId { get; set; }

        [Required, StringLength(100)]
        public string Username { get; set; } = string.Empty;

        [StringLength(256), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [StringLength(20)]
        public string Pincode { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Mobile { get; set; } = string.Empty;

        [Phone, StringLength(30)]
        public string AlternateMobile { get; set; } = string.Empty;

        [Required, StringLength(30)]
        public string Adhar { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int BranchId { get; set; }
    }

    public class SalesInvoiceTemplateOption
    {
        public int Id { get; set; }
        public string TemplateName { get; set; } = string.Empty;
    }

    public class SalesInvoiceTemplateSettingsModel
    {
        public int SelectedTemplateId { get; set; }
        public bool IncludeServiceCharges { get; set; }
        public bool IncludeOtherServiceCharges { get; set; }
        public bool IncludeDiscount { get; set; }
        public List<SalesInvoiceTemplateOption> Templates { get; set; } = new();
    }

    public class SalesInvoicePrintModel
    {
        public string TemplateName { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string LogoPath { get; set; } = string.Empty;
        public string BranchAddress { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public decimal TotalServiceCharge { get; set; }
        public decimal TotalOtherServiceCharge { get; set; }
        public decimal TotalDiscount { get; set; }
        public bool IncludeServiceCharges { get; set; }
        public bool IncludeOtherServiceCharges { get; set; }
        public bool IncludeDiscount { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Total { get; set; }
        public List<SalesInvoicePrintLine> Lines { get; set; } = new();
    }

    public class SalesInvoicePrintLine
    {
        public string Description { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public decimal Quantity { get; set; } = 1;
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
    }

    public class LoginTokenResult
    {
        public int UserId { get; set; }
        public string PasswordHash { get; set; } = string.Empty;
        public string TokenNumber { get; set; } = string.Empty;
    }
}
