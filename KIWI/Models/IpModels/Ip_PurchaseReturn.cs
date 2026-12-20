namespace KIWI.Models.IpModels
{
    public class Ip_PurchaseReturn
    {
        public long VoucherMasterId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public int VoucherTypeId { get; set; }
        public int LedgerId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalQty { get; set; }
        public DateTime VoucherDate { get; set; }
        public int UserId { get; set; }
        public int BranchId { get; set; }
        public long PurchaseReturnMasterId { get; set; }
        public string LedgerName { get; set; }
        public List<Ip_PurchaseReturnDetails> PurchaseReturnDetails { get; set; } = new();
    }

    public class Ip_PurchaseReturnDetails
    {
        public long PurchaseReturnDetailsId { get; set; }
        public int StockItemId { get; set; }
        public int ColorId { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public decimal Qty { get; set; }
        public string BoxNumber { get; set; } = string.Empty;
        public string ColorName { get; set; } = string.Empty;
        public string StockItemName { get; set; } = string.Empty;
    }

    public class Ip_PurchaseReturnLookup
    {
        public string InvoiceNumber { get; set; } = string.Empty;
        public long PurchaseInvoiceMasterId { get; set; }
        public int LedgerId { get; set; }
        public List<Ip_PurchaseReturnDetails> Details { get; set; } = new();
    }
}
