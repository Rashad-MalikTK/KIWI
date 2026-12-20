namespace KIWI.Models.IpModels
{
    public class Ip_SalesInvoice
    {
        public long VoucherMasterId { get; set; }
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
        public long SalesInvoiceMasterId { get; set; }
        public List<Ip_SalesInvoiceDetails> SalesInvoiceDetails { get; set; } = new();
    }

    public class Ip_SalesInvoiceDetails
    {
        public long SalesInvoiceDetailsId { get; set; }
        public int StockItemId { get; set; }
        public int SizeId { get; set; }
        public int ColorId { get; set; }
        public long BarcodeDetailsId { get; set; }
        public decimal Rate { get; set; }
        public decimal ServiceRate { get; set; }
        public decimal OtherServiceRate { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal NetAmount { get; set; }
        public int UserId { get; set; }
        public DateTime RowDate { get; set; }
        public string Barcode { get; set; }
        public string StockItemName {get; set;}
        public string Size { get; set;}
        public string Color { get; set;}
    }
}
