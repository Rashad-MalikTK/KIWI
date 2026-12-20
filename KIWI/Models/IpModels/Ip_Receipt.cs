using System.ComponentModel.DataAnnotations;

namespace KIWI.Models.IpModels
{
    public class Ip_Receipt
    {
        public long Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        [Required]
        public string ReceiptMode { get; set; } = "Cash";

        [DataType(DataType.Date)]
        public DateTime ReceiptDate { get; set; } = DateTime.Today;

        [Range(1, int.MaxValue)]
        public int CashLedgerId { get; set; }

        [Range(1, int.MaxValue)]
        public int ToLedgerId { get; set; }

        [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
        public decimal Amount { get; set; }

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
