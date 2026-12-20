namespace KIWI.Models.IpModels
{
    public class Ip_BarcodeLookup
    {
        public long BarcodeDetailsId { get; set; }
        public string Barcode { get; set; }
        public int StockItemId { get; set; }
        public string StockItemName { get; set; }
        public int SizeId { get; set; }
        public string SizeName { get; set; }
        public int ColorId { get; set; }
        public string ColorName { get; set; }
        public decimal SellingRate { get; set; }
        public decimal SellingServiceRate { get; set; }
        public decimal SellingOtherServiceRate { get; set; }
        public decimal SellingDiscount { get; set; }
        public int LedgerId { get; set; }
        public string LedgerName { get; set; } = string.Empty;
    }
}
