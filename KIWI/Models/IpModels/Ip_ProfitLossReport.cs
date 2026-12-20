namespace KIWI.Models.IpModels
{
    public class Ip_ProfitLossReport
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal GrossProfit { get; set; }
        public decimal NetProfit { get; set; }
        public decimal ProfitLossPercentage { get; set; }
        public List<Ip_ProfitLossDetail> Details { get; set; } = new();
    }

    public class Ip_ProfitLossDetail
    {
        public int SlNo { get; set; }
        public DateTime TransactionDate { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string TransactionType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
