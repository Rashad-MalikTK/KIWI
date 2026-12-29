namespace KIWI.Models.IpModels
{
    public class Ip_PurchaseInvoice
    {
        public int VoucherMasterId { get; set; }
        public string InvoiceNumber { get; set; }
        public int VoucherTypeId { get; set; }
        public int LedgerId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalQty { get; set; }
        public DateTime VoucherDate { get; set; }
        public int UserId { get; set; }
        public int BranchId { get; set; }
        public long PurchaseInvoiceMasterId { get; set; }
        public string PaymentMode { get; set; }
        public int PaymentLedgerId { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal RoundOff { get; set; }
        public string NewLedgerName { get; set; }
        public string NewLedgerPhone { get; set; }
        public List<Ip_PurchaseInvoiceDetails> purchaseInvoiceDetails { get; set; }
    }

    public class Ip_PurchaseInvoiceDetails
    {
        public long PurchaseInvoiceDetailsId { get; set; }

        public int StockItemId { get; set; }
        public int ColorId { get; set; }
        public decimal Amount { get; set; }
        public decimal Qty { get; set; }
        public string BoxNumber { get; set; }
        public decimal PurchaseRate { get; set; }
    }

    public class Ip_FinanceEntry
    {
        public long VoucherMasterId { get; set; }
        public int LedgerId { get; set; }
        public int VoucherTypeId { get; set; }
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public int UserId { get; set; }
        public int BranchId { get; set; }
        public int DeleteStatus { get; set; }
    }

    public class SRVC_GetAllPurchaseInvoice
    {
        public string InvoiceNumber { get; set; }
        public long VoucherMasterId { get; set; }
        public long PurchaseInvoiceMasterId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal NetAmount { get; set; }
    }
    public class SRVC_PartialLedgerCreate_Model
    {
        public string NewLedgerName { get; set; }
        public string NewLedgerPhone { get; set; }
        public string LedgerKind { get; set; }
        public string Code { get; set; }
        public int UserId { get; set; }
        public int BranchId { get; set; }
    }
}
