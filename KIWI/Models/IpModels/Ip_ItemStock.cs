namespace KIWI.Models.IpModels
{
    public class Ip_ItemStock
    {
        public int Id { get; set; }
        public string StockItemName { get; set;  }
        public string StockItemCode { get; set; }
        public int ItemGroupId { get; set; }
        public int DesignstyleId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int UserId { get; set; }
        public bool IsActive { get; set; }

    }
}
