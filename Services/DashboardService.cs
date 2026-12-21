using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;

namespace WinFormsApp2.Services
{
    public sealed class DashboardInvoiceRow
    {
        public int Id { get; init; }
        public string CustomerName { get; init; } = string.Empty;
        public DateTime Date { get; init; }
        public decimal Sale { get; init; }
        public decimal Credit { get; init; }
    }

    public sealed class DashboardTopProduct
    {
        public string ProductName { get; init; } = string.Empty;
        public int QtySold { get; init; }
        public decimal Revenue { get; init; }
    }

    public sealed class DashboardLowStockItem
    {
        public string ProductName { get; init; } = string.Empty;
        public int Qty { get; init; }
    }

    public sealed class DashboardDaySales
    {
        public DateTime Date { get; init; }
        public decimal Total { get; init; }
    }

    public sealed class DashboardData
    {
        public decimal TodaySales { get; init; }
        public int TodayInvoiceCount { get; init; }
        public decimal TotalOutstandingCredit { get; init; }
        public decimal StockValueRetail { get; init; }
        public decimal StockValueCost { get; init; }
        public int LowStockCount { get; init; }
        public IReadOnlyList<DashboardLowStockItem> LowStockItems { get; init; } = Array.Empty<DashboardLowStockItem>();
        public IReadOnlyList<DashboardInvoiceRow> RecentInvoices { get; init; } = Array.Empty<DashboardInvoiceRow>();
        public IReadOnlyList<DashboardTopProduct> TopProducts { get; init; } = Array.Empty<DashboardTopProduct>();
        public IReadOnlyList<DashboardDaySales> SalesLast7Days { get; init; } = Array.Empty<DashboardDaySales>();
    }

    /// <summary>
    /// Read-only dashboard queries. One AppDbContext per call, no writes, no transactions.
    /// </summary>
    public static class DashboardService
    {
        public const int LowStockThreshold = 5;

        public static DashboardData Load()
        {
            return LoadAsync(CancellationToken.None).GetAwaiter().GetResult();
        }

        /// <summary>Async read-only load used by the dashboard screen (ToListAsync).</summary>
        public static async Task<DashboardData> LoadAsync(CancellationToken cancellationToken = default)
        {
            using var ctx = DatabaseService.CreateContext();

            DateTime today = DateTime.Today;
            DateTime tomorrow = today.AddDays(1);
            DateTime weekStart = today.AddDays(-6);
            DateTime soldSince = today.AddDays(-30);

            // Today's sales total and invoice count
            var todaysInvoices = await ctx.Invoices
                .AsNoTracking()
                .Where(i => i.Date >= today && i.Date < tomorrow)
                .Select(i => new { i.Sale })
                .ToListAsync(cancellationToken);

            decimal todaySales = 0m;
            foreach (var inv in todaysInvoices)
                todaySales += inv.Sale;

            // Total outstanding credit across customers
            var customerCredits = await ctx.Customers
                .AsNoTracking()
                .Select(c => new { c.Credit })
                .ToListAsync(cancellationToken);

            decimal outstandingCredit = 0m;
            foreach (var c in customerCredits)
                outstandingCredit += c.Credit;

            // Stock value at retail and at cost, low stock count/list
            var products = await ctx.Products
                .AsNoTracking()
                .Select(p => new { p.Name, p.Qty, p.Price, p.Retail })
                .ToListAsync(cancellationToken);

            decimal stockRetail = 0m, stockCost = 0m;
            foreach (var p in products)
            {
                stockRetail += p.Retail * p.Qty;
                stockCost += p.Price * p.Qty;
            }

            int lowStockCount = 0;
            var lowStock = new List<DashboardLowStockItem>();
            foreach (var p in products.Where(p => p.Qty <= LowStockThreshold)
                                      .OrderBy(p => p.Qty)
                                      .ThenBy(p => p.Name))
            {
                lowStockCount++;
                if (lowStock.Count < 6)
                    lowStock.Add(new DashboardLowStockItem { ProductName = p.Name, Qty = p.Qty });
            }

            // Last 8 invoices
            var recentRows = await ctx.Invoices
                .AsNoTracking()
                .OrderByDescending(i => i.Date)
                .ThenByDescending(i => i.Id)
                .Select(i => new { i.Id, i.CustomerName, i.Date, i.Sale, i.Credit })
                .Take(8)
                .ToListAsync(cancellationToken);

            var recentInvoices = recentRows
                .Select(i => new DashboardInvoiceRow
                {
                    Id = i.Id,
                    CustomerName = i.CustomerName,
                    Date = i.Date,
                    Sale = i.Sale,
                    Credit = i.Credit
                })
                .ToList();

            // Top 5 products by quantity sold in the last 30 days
            var soldLines = await (from d in ctx.InvoiceDetails.AsNoTracking()
                                   join i in ctx.Invoices.AsNoTracking() on d.InvoiceId equals i.Id
                                   where i.Date >= soldSince
                                   select new { d.Pname, d.Qty, d.Tp })
                                  .ToListAsync(cancellationToken);

            var topProducts = soldLines
                .GroupBy(x => x.Pname)
                .Select(g => new DashboardTopProduct
                {
                    ProductName = g.Key,
                    QtySold = g.Sum(x => x.Qty),
                    Revenue = g.Sum(x => x.Tp)
                })
                .OrderByDescending(x => x.QtySold)
                .ThenBy(x => x.ProductName)
                .Take(5)
                .ToList();

            // Sales per day for the last 7 days
            var weekInvoices = await ctx.Invoices
                .AsNoTracking()
                .Where(i => i.Date >= weekStart && i.Date < tomorrow)
                .Select(i => new { i.Date, i.Sale })
                .ToListAsync(cancellationToken);

            var dayTotals = new Dictionary<DateTime, decimal>();
            for (int d = 0; d < 7; d++)
                dayTotals[today.AddDays(-6 + d)] = 0m;

            foreach (var inv in weekInvoices)
            {
                DateTime day = inv.Date.Date;
                if (dayTotals.ContainsKey(day))
                    dayTotals[day] += inv.Sale;
            }

            var last7Days = dayTotals
                .OrderBy(kv => kv.Key)
                .Select(kv => new DashboardDaySales { Date = kv.Key, Total = kv.Value })
                .ToList();

            return new DashboardData
            {
                TodaySales = todaySales,
                TodayInvoiceCount = todaysInvoices.Count,
                TotalOutstandingCredit = outstandingCredit,
                StockValueRetail = stockRetail,
                StockValueCost = stockCost,
                LowStockCount = lowStockCount,
                LowStockItems = lowStock,
                RecentInvoices = recentInvoices,
                TopProducts = topProducts,
                SalesLast7Days = last7Days
            };
        }
    }
}
