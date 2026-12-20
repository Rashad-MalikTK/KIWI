using System.ComponentModel.DataAnnotations;

namespace KIWI.Models.IpModels
{
    public class Ip_Payment
    {
        public long Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        [Required]
        public string PaymentMode { get; set; } = "Cash";

        [DataType(DataType.Date)]
        public DateTime PaymentDate { get; set; } = DateTime.Today;

        [Range(1, double.MaxValue)]
        public int CashLedgerId { get; set; }

        [Range(1, int.MaxValue)]
        public int ToLedgerId { get; set; }

        [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
        public decimal Amount { get; set; }

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
        public int UserId { get; set; } 
        public int BranchId { get; set; }
    }
}
