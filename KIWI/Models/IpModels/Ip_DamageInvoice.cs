using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.Data;

namespace KIWI.Models.IpModels
{
    public class Ip_DamageInvoice
    {
        public long VoucherMasterId { get; set; }
        public long DamageMasterId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        [Range(1, int.MaxValue)] public int VoucherTypeId { get; set; }
        [Range(1, int.MaxValue)] public int LedgerId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalQty { get; set; }
        public DateTime VoucherDate { get; set; } = DateTime.Today;
        public int UserId { get; set; }
        public int BranchId { get; set; }
        public List<Ip_DamageInvoiceDetail> Details { get; set; } = new();
    }

    public class Ip_DamageInvoiceDetail
    {
        public long DamageDetailsId { get; set; }
        [Range(1, int.MaxValue)] public int StockItemId { get; set; }
        [Range(1, int.MaxValue)] public int ColorId { get; set; }
        [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
        public decimal Qty { get; set; }
        [StringLength(100)] public string BoxNumber { get; set; } = string.Empty;
        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public string StockItemName { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
    }

    public class Ip_DamageInvoiceFilterModel
    {
        [DataType(DataType.Date)] public DateTime FromDate { get; set; }
        [DataType(DataType.Date)] public DateTime ToDate { get; set; }
        [BindNever] public int BranchId { get; set; }
        [BindNever] public int IsAdmin { get; set; }
        [BindNever] public int CompanyId { get; set; }
        [StringLength(50)] public string? InvoiceNo { get; set; }
        [BindNever, ValidateNever] public DataTable Data { get; set; } = new();
    }
}
