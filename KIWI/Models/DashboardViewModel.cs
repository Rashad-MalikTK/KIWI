namespace KIWI.Models
{
    public sealed class DashboardViewModel
    {
        public int ItemGroupCount { get; init; }
        public int StockItemCount { get; init; }
        public int AccountGroupCount { get; init; }
        public int AccountLedgerCount { get; init; }

        public decimal TotalSales { get; init; } = 128450.00m;
        public decimal TotalRevenue { get; init; } = 96420.00m;
        public decimal OutstandingPayments { get; init; } = 18400.00m;
        public int TotalInvoices { get; init; } = 86;
        public int SalesChange { get; init; } = 18;
        public int RevenueChange { get; init; } = 12;
        public int OutstandingChange { get; init; } = -7;
        public int InvoiceChange { get; init; } = 24;

        public IReadOnlyList<int> MonthlyRevenue { get; init; } = new[] { 42, 58, 49, 72, 66, 88 };
        public IReadOnlyList<DashboardInvoice> RecentInvoices { get; init; } = new[]
        {
            new DashboardInvoice("INV-1048", "Northwind Retail", 8450.00m, "Paid"),
            new DashboardInvoice("INV-1047", "Bluebird Stores", 5280.00m, "Pending"),
            new DashboardInvoice("INV-1046", "Urban Basket", 3125.00m, "Paid"),
            new DashboardInvoice("INV-1045", "Greenline Market", 2140.00m, "Overdue")
        };

        public IReadOnlyList<DashboardPayment> PaymentSummary { get; init; } = new[]
        {
            new DashboardPayment("Collected", 72, "#6be6b8"),
            new DashboardPayment("Pending", 18, "#f2c879"),
            new DashboardPayment("Overdue", 10, "#cf6c72")
        };

        public int TotalMasterRecords => ItemGroupCount + StockItemCount + AccountGroupCount + AccountLedgerCount;
    }

    public sealed record DashboardInvoice(string Number, string Customer, decimal Amount, string Status);

    public sealed record DashboardPayment(string Label, int Percentage, string Color);
}
