namespace KIWI.Models.IpModels
{
    public class Ip_SalesSummaryReport
    {
        public int SlNo { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string CreatedUser { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal TotalQty { get; set; }
        public decimal Discount { get; set; }
        public long SalesInvoiceMasterId { get; set; }
    }

    public class Ip_SalesInvoiceDetailReport
    {
        public int SlNo { get; set; }
        public string StockItemName { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalQty { get; set; }
        public string BoxNumber { get; set; }
    }
}
