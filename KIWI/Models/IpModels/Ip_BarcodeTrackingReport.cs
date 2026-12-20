namespace KIWI.Models.IpModels
{
    public class Ip_BarcodeTrackingReport
    {
        public int SlNo { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public string LedgerName { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string CreatedUser { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal ServiceAmount { get; set; }
        public decimal OtherServiceCharge { get; set; }
        public decimal Discount { get; set; }
        public string VoucherTypeName { get; set; } = string.Empty;
    }
}
