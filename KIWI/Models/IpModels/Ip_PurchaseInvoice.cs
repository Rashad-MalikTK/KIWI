namespace KIWI.Models.IpModels
{
    public class Ip_PurchaseInvoice
    {
        public int VoucherMasterId { get; set; }
        public string InvoiceNumber { get; set; }
        public int VoucherTypeId { get; set; }
        public int LedgerId { get; set; }
        public decimal TotalServiceCharge { get; set; }
        public decimal TotalOtherServiceCharge { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal NetAmount { get; set; }
        public DateTime VoucherDate { get; set; }
        public int UserId { get; set; }
        public int BranchId { get; set; }
        public long PurchaseInvoiceMasterId { get; set; }
        public List<Ip_PurchaseInvoiceDetails> purchaseInvoiceDetails { get; set; }
    }

    public class Ip_PurchaseInvoiceDetails
    {
        public long PurchaseInvoiceDetailsId { get; set; }

        public int StockItemId { get; set; }
        public int SizeId { get; set; }
        public int ColorId { get; set; }
        public long BarcodeDetailsId { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string Barcode { get; set; }
        public decimal PurchaseRate { get; set; }
        public decimal PurchaseServiceRate { get; set; }
        public decimal PurchaseOtherServiceRate { get; set; }
        public decimal PurchaseDiscount { get; set; }
        public decimal SellingRate { get; set; }
        public decimal SellingServiceRate { get; set; }
        public decimal SellingOtherServiceRate { get; set; }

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
}
