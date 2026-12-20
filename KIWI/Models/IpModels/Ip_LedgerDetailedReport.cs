namespace KIWI.Models.IpModels
{
    public class Ip_LedgerDetailedReport
    {
        public string LedgerName { get; set; } = string.Empty;
        public string InvoiceNumber { get; set; } = string.Empty;
        public decimal Credit { get; set; }
        public decimal Debit { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
