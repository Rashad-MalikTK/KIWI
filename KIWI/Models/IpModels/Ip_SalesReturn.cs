namespace KIWI.Models.IpModels
{
    public class Ip_SalesReturn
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
        public long SalesReturnMasterId { get; set; }
        public List<Ip_SalesReturnDetails> SalesReturnDetails { get; set; } = new();
    }

    public class Ip_SalesReturnDetails
    {
        public long SalesReturnDetailsId { get; set; }
        public int StockItemId { get; set; }
        public int ColorId { get; set; }
        public decimal Rate { get; set; }
        public decimal Amount { get; set; }
        public decimal TotalQty { get; set; }
        public string BoxNUmber { get; set; }
        public string StockItemName { get; set; }
        public string ColorName { get; set; }
    }

    public class Ip_SalesReturnLookup
    {
        public string InvoiceNumber { get; set; }
        public long SalesInvoiceMasterId { get; set; }
        public int LedgerId { get; set; }
        public List<Ip_SalesReturnDetails> Details { get; set; } = new();
    }
}
