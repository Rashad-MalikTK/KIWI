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
        public decimal Discount { get; set; }
        public decimal TotalQty { get; set; }
        public long PurchaseInvoiceMasterId { get; set; }
    }
    public class Ip_PurchaseInvoiceDetailReport
    {
        public int SlNo { get; set; }
        public string StockItemName { get; set; } = string.Empty;
        public string BoxNumber { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalQty { get; set; }
    }
}
