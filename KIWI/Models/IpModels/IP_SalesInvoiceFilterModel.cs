using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Data;

namespace KIWI.Models.IpModels
{
    public class IP_SalesInvoiceFilterModel
    {
        [DataType(DataType.Date)]
        public DateTime FromDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime ToDate { get; set; }

        [BindNever] public int BranchId { get; set; }
        [BindNever] public int IsAdmin { get; set; }
        [BindNever] public int CompanyId { get; set; }
        [StringLength(50)]
        public string? InvoiceNo { get; set; }

        // Result set only; never bound or validated
        [BindNever, ValidateNever]
        public DataTable Data { get; set; } = new DataTable();
    }
    public class IP_PurchaseInvoiceFilterModel
    {
        [DataType(DataType.Date)] public DateTime FromDate { get; set; }
        [DataType(DataType.Date)] public DateTime ToDate { get; set; }

        [BindNever] public int BranchId { get; set; }
        [BindNever] public int IsAdmin { get; set; }
        [BindNever] public int CompanyId { get; set; }

        [StringLength(50)]
        public string? InvoiceNo { get; set; }

        [BindNever, ValidateNever]
        public DataTable Data { get; set; } = new DataTable();
    }
    public class IP_SalesReturnFilterModel
    {
        [DataType(DataType.Date)] public DateTime FromDate { get; set; }
        [DataType(DataType.Date)] public DateTime ToDate { get; set; }

        [BindNever] public int BranchId { get; set; }
        [BindNever] public int IsAdmin { get; set; }
        [BindNever] public int CompanyId { get; set; }

        [StringLength(50)]
        public string? InvoiceNo { get; set; }

        [BindNever, ValidateNever]
        public DataTable Data { get; set; } = new DataTable();
    }
}
