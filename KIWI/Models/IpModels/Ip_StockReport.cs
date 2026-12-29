namespace KIWI.Models.IpModels
{
    public class Ip_StockReport
    {
        public int SlNo { get; set; }
        public string StockItemName { get; set; } = string.Empty;
        public string BoxNumber { get; set; }
        public decimal TotalQty { get; set; }
    }
}
