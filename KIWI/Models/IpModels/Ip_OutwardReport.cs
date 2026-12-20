namespace KIWI.Models.IpModels
{
    public class Ip_OutwardReport
    {
        public int SlNo { get; set; }
        public DateTime LastTransactionDate { get; set; }
        public string LastInvoiceNumber { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string SizeName { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public decimal PurchaseNetAmount { get; set; }
        public decimal SellingNetAmount { get; set; }
    }
}
