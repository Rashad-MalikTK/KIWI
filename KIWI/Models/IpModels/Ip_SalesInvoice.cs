namespace KIWI.Models.IpModels
{
    public class Ip_SalesInvoice
    {
        public long VoucherMasterId { get; set; }
        public string InvoiceNumber { get; set; }
        public int VoucherTypeId { get; set; }
        public int LedgerId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalQty { get; set; }
        public DateTime VoucherDate { get; set; }
        public int UserId { get; set; }
        public int BranchId { get; set; }
        public long SalesInvoiceMasterId { get; set; }
        public decimal RoundOff { get; set; }
        public string PaymentMode { get; set; }
        public int PaymentLedgerId { get; set; }
        public decimal PaymentAmount { get; set; }
        public string NewLedgerName { get; set; }
        public string NewLedgerPhone { get; set; }

        public List<Ip_SalesInvoiceDetails> SalesInvoiceDetails { get; set; } = new();
    }

    public class Ip_SalesInvoiceDetails
    {
        public long SalesInvoiceDetailsId { get; set; }
        public int StockItemId { get; set; }
        public int ColorId { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public decimal Qty { get; set; }
        public int UserId { get; set; }
        public DateTime RowDate { get; set; }
        public string StockItemName {get; set;}
        public string BoxNumber {get; set;}
        public string Color { get; set;}
    }
}
