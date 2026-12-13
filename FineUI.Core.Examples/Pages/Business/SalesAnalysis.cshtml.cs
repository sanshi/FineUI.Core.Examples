using System;
using System.Linq;
using static FineUI.Core.Examples.Pages.Business.BusinessData;

namespace FineUI.Core.Examples.Pages.Business
{
    public partial class SalesAnalysisModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindSales();
            }
        }

        protected void Period_Changed(object sender, EventArgs e)
        {
            BindSales();
        }

        protected void Month_Changed(object sender, EventArgs e)
        {
            BindSales(Month.SelectedValue);
        }

        protected void Trend_PointClick(object sender, ChartPointEventArgs e)
        {
            BindSales(e.PointID);
        }

        private void BindSales(string monthId = null)
        {
            // 图表保留当前季度或全年。先从同一批订单生成可用月份，再匹配点击的业务键。
            int.TryParse(Period.SelectedValue, out int quarter);
            if (quarter < 1 || quarter > 4)
            {
                quarter = 0;
            }
            string period = quarter == 0 ? "全年" : "第" + "一二三四"[quarter - 1] + "季度";
            var orders = BusinessData.Orders(HttpContext.Session)
                .Where(o => quarter == 0 || o.Quarter == quarter).ToList();
            var months = orders.GroupBy(o => o.Month).OrderBy(g => g.Key).Select(g => new
            {
                Id = $"2026-{g.Key:00}", Category = $"{g.Key}月", Amount = g.Sum(o => o.Amount)
            }).ToList();

            Trend.DataSource = months;
            Trend.DataBind();
            var selected = months.FirstOrDefault(m => m.Id == monthId);
            Month.DataSource = months;
            Month.DataBind();
            Month.SelectedValue = selected?.Id ?? "";
            TrendPanel.Title = $"月度销售额（元） · {period}";
            var rows = selected == null ? orders : orders.Where(o => o.Date.StartsWith(selected.Id, StringComparison.Ordinal)).ToList();
            string scope = selected?.Category ?? period;
            int amount = rows.Sum(o => o.Amount);
            int customerCount = rows.Select(o => o.CustomerId).Distinct().Count();
            int average = rows.Count == 0 ? 0 : (int)Math.Round((decimal)amount / rows.Count, MidpointRounding.AwayFromZero);
            Total.Text = $"{customerCount} 家客户　平均每单 {Money(average)}";

            Products.Title = $"{scope}产品销售额";
            Products.DataSource = rows.GroupBy(o => o.Sku).Select(g =>
            {
                int sales = g.Sum(o => o.Amount);
                return new
                {
                    Sku = g.Key, Product = g.First().ProductName, Count = g.Count(), Amount = sales,
                    Share = amount == 0 ? 0 : Math.Round(100.0 * sales / amount, 1, MidpointRounding.AwayFromZero)
                };
            }).OrderByDescending(p => p.Amount).ThenBy(p => p.Sku, StringComparer.Ordinal).ToList();
            Products.DataBind();
            BindOrderLines(Details, HttpContext.Session, rows, scope + "订单");
        }
    }
}
