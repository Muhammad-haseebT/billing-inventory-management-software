using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp2.Services;
using WinFormsApp2.UI;
using WinFormsApp2.UI.Controls;

namespace WinFormsApp2
{
    public partial class UserControl1 : UserControl
    {
        private bool _loadedOnce;
        private CancellationTokenSource? _loadCts;
        private int _loadVersion;

        public UserControl1()
        {
            InitializeComponent();
            Theme.ApplyPage(this);
            Theme.StyleGrid(gridRecentInvoices);
            Theme.StyleGrid(gridTopProducts);
            Theme.AlignRight(gridRecentInvoices, "ColumnRecentSale", "ColumnRecentCredit", "ColumnRecentId");
            foreach (var (name, min, weight) in new[] { ("ColumnRecentDate", 90, 120), ("ColumnRecentSale", 70, 100), ("ColumnRecentCredit", 70, 100) })
            {
                var c = gridRecentInvoices.Columns[name];
                if (c != null) { c.MinimumWidth = min; c.FillWeight = weight; }
            }
            var recentCustomerCol = gridRecentInvoices.Columns["ColumnRecentCustomer"];
            if (recentCustomerCol != null)
            {
                recentCustomerCol.MinimumWidth = 200;
                recentCustomerCol.FillWeight = 220;
                recentCustomerCol.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                recentCustomerCol.ToolTipText = "Customer";
            }
            Theme.AlignRight(gridTopProducts, "ColumnTopQty", "ColumnTopRevenue");
            Theme.StyleSecondaryButton(btnRefreshDashboard);
            emptyStateRecent.Icon = FontAwesome.Sharp.IconChar.FileInvoice;
            emptyStateTop.Icon = FontAwesome.Sharp.IconChar.Tag;
                        ApplyDesign();
            label1.Height = 38;
            labelSub.ForeColor = Theme.TextPrimary;
            labelSub.Height = 24;
            panel1.Margin = Padding.Empty;
            this.Load += (s, e) => this.BeginInvoke(new Action(() => WinFormsApp2.UI.TabOrder.Apply(this)));
            this.Disposed += (s, e) => DisposeLoadCancellation();
        }

        private void ApplyDesign()
        {
            btnRefreshDashboard.AccessibleName = "Refresh dashboard";
            gridRecentInvoices.AccessibleName = "Recent invoices";
            gridTopProducts.AccessibleName = "Top products";
        }

        /// <summary>Called when the host switches to the dashboard screen.</summary>
        public void NotifyShown()
        {
            _ = LoadDashboardAsync();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                string userName = (Form1.f != null && Form1.f.tb != null) ? Form1.f.tb.Text : string.Empty;

                if (!string.IsNullOrWhiteSpace(userName))
                {
                    int hour = DateTime.Now.Hour;
                    string greeting = hour < 12 ? "Good morning" : (hour < 17 ? "Good afternoon" : "Good evening");
                    if (hour < 5) greeting = "Good evening";
                    label1.Text = $"{greeting}, {userName}";
                }
                else
                {
                    label1.Text = "Welcome";
                }

                labelSub.Text = DateTime.Today.ToString("dddd, dd MMMM yyyy");

                _loadedOnce = true;
                _ = LoadDashboardAsync();
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible && _loadedOnce && !DesignMode)
                _ = LoadDashboardAsync();
        }

        private void btnRefreshDashboard_Click(object sender, EventArgs e)
        {
            _ = LoadDashboardAsync();
        }

        private async Task LoadDashboardAsync()
        {
            // NEW-005: cancel and dispose the previous source; the old load catches its end.
            CancellationTokenSource? previous = _loadCts;
            var cts = new CancellationTokenSource();
            _loadCts = cts;
            previous?.Cancel();
            previous?.Dispose();
            CancellationToken token = cts.Token;
            int version = ++_loadVersion;

            labelDashboardError.Visible = false;
            Cursor = Cursors.WaitCursor;
            UseWaitCursor = true;

            try
            {
                DashboardData data = await DashboardService.LoadAsync(token);
                if (IsDisposed || token.IsCancellationRequested || version != _loadVersion) return;

                labelTodaySales.Text = Theme.Money(data.TodaySales);
                labelOutstandingCredit.Text = Theme.Money(data.TotalOutstandingCredit);
                labelStockValue.Text = Theme.Money(data.StockValueRetail);
                labelLowStockCount.Text = data.LowStockCount.ToString();

                toolTipDashboard.SetToolTip(labelTodaySales,
                    $"{data.TodayInvoiceCount} invoice(s) today");
                toolTipDashboard.SetToolTip(labelStockValue,
                    $"Retail value {Theme.Money(data.StockValueRetail)} - Cost value {Theme.Money(data.StockValueCost)}");

                var chartPoints = new List<(string Label, decimal Value)>();
                foreach (var day in data.SalesLast7Days)
                    chartPoints.Add((day.Date.ToString("ddd"), day.Total));
                barChart1.SetData(chartPoints);

                PopulateLowStock(data.LowStockItems);

                gridRecentInvoices.Rows.Clear();
                foreach (var inv in data.RecentInvoices)
                {
                    gridRecentInvoices.Rows.Add(
                        inv.Id.ToString(),
                        inv.CustomerName,
                        inv.Date.ToString("dd MMM yyyy"),
                        Theme.Money(inv.Sale),
                        Theme.Money(inv.Credit));
                }
                emptyStateRecent.UpdateState(gridRecentInvoices, "No invoices yet");

                gridTopProducts.Rows.Clear();
                foreach (var p in data.TopProducts)
                {
                    gridTopProducts.Rows.Add(
                        p.ProductName,
                        p.QtySold.ToString(),
                        Theme.Money(p.Revenue));
                }
                emptyStateTop.UpdateState(gridTopProducts, "No sales in the last 30 days");
            }
            catch (OperationCanceledException)
            {
                // A newer load replaced this one.
            }
            catch (ObjectDisposedException)
            {
                // The previous token source was disposed after a newer load replaced it.
            }
            catch
            {
                if (!IsDisposed && version == _loadVersion)
                {
                    labelDashboardError.Text = "Could not load dashboard data.";
                    labelDashboardError.Visible = true;
                }
            }
            finally
            {
                if (!IsDisposed && version == _loadVersion)
                {
                    Cursor = Cursors.Default;
                    UseWaitCursor = false;
                }
            }
        }

        private void DisposeLoadCancellation()
        {
            _loadCts?.Cancel();
            _loadCts?.Dispose();
            _loadCts = null;
        }

        private void PopulateLowStock(IReadOnlyList<DashboardLowStockItem> items)
        {
            tableLowStock.SuspendLayout();
            foreach (Control c in tableLowStock.Controls.Cast<Control>().ToList())
                c.Dispose();
            tableLowStock.Controls.Clear();
            tableLowStock.RowStyles.Clear();
            tableLowStock.ColumnCount = 2;
            tableLowStock.RowCount = 0;

            if (items.Count == 0)
            {
                tableLowStock.RowCount = 1;
                tableLowStock.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
                var allGood = new Label
                {
                    AutoSize = false,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = Theme.BodyFont,
                    ForeColor = Theme.TextPrimary,
                    BackColor = Theme.CardBg,
                    Text = "All products are well stocked."
                };
                tableLowStock.Controls.Add(allGood, 0, 0);
                tableLowStock.SetColumnSpan(allGood, 2);
            }
            else
            {
                int row = 0;
                foreach (var item in items)
                {
                    tableLowStock.RowCount = row + 1;
                    tableLowStock.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));

                    var nameLabel = new Label
                    {
                        AutoSize = false,
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Font = Theme.BodyFont,
                        ForeColor = Theme.TextPrimary,
                        BackColor = Theme.CardBg,
                        AutoEllipsis = true,
                        Text = item.ProductName,
                        Margin = Padding.Empty
                    };

                    bool outOfStock = item.Qty <= 0;
                    var badge = new Label
                    {
                        AutoSize = false,
                        Size = new Size(52, 24),
                        Anchor = AnchorStyles.Right,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = Theme.SmallFont,
                        BackColor = outOfStock ? Theme.DangerSoft : Theme.WarningSoft,
                        ForeColor = outOfStock ? Color.FromArgb(0x99, 0x1B, 0x1B) : Color.FromArgb(0x92, 0x40, 0x02),
                        Text = item.Qty.ToString(),
                        Margin = new Padding(8, 4, 0, 4)
                    };

                    tableLowStock.Controls.Add(nameLabel, 0, row);
                    tableLowStock.Controls.Add(badge, 1, row);
                    row++;
                }
            }

            tableLowStock.ResumeLayout();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
