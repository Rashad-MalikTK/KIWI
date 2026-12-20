namespace KIWI.Models.IpModels
{
    public class Ip_LedgerReport
    {
        public int LedgerId { get; set; }
        public string LedgerName { get; set; } = string.Empty;
        public decimal TotalCredit { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal Balance => TotalDebit - TotalCredit;
    }
}
