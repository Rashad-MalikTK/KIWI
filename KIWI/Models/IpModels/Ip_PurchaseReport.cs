namespace KIWI.Models.IpModels
{
    /// <summary>
    /// Purchase Summary Report Model
    /// Contains aggregated purchase invoice data for reporting
    /// </summary>
    public class Ip_PurchaseSummaryReport
    {
        public int SlNo { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string CreatedUser { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal NetAmount { get; set; }
        public decimal ServiceCharge { get; set; }
        public decimal OtherServiceCharge { get; set; }
        public decimal Discount { get; set; }
        public long PurchaseInvoiceMasterId { get; set; }
    }

    /// <summary>
    /// Purchase Invoice Detail Report Model
    /// Contains barcode-level details for a specific purchase invoice
    /// </summary>
    public class Ip_PurchaseInvoiceDetailReport
    {
        public int SlNo { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string StockItemName { get; set; } = string.Empty;
        public string SizeName { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public decimal ServiceRate { get; set; }
        public decimal OtherServiceRate { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal NetAmount { get; set; }
    }
}
