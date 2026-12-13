using System;
using System.Collections.Generic;
using System.Linq;
using static FineUI.Core.Examples.Pages.Business.BusinessData;

namespace FineUI.Core.Examples.Pages.Business
{
    public partial class SalesReviewModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindReview(BusinessData.Orders(HttpContext.Session));
            }
        }

        private void BindReview(List<Order> orders, string caption = "全部订单")
        {
            Snapshot.Text = orders.Sum(o => o.Revision).ToString();
            Annual.Text = $"2026 年　{orders.Count} 笔　合计 {Money(orders.Sum(o => o.Amount))}";
            Review.DataSource = orders.GroupBy(o => o.Sku).Select(group =>
            {
                var quarters = new int[4];
                foreach (var order in group)
                {
                    quarters[order.Quarter - 1] += order.Amount;
                }
                return new
                {
                    Sku = group.Key, group.First().Product,
                    Q1 = quarters[0], Q2 = quarters[1], Q3 = quarters[2], Q4 = quarters[3]
                };
            }).ToList();
            Review.DataBind();
            BindOrderLines(Details, HttpContext.Session, orders, caption);
        }

        protected void Inspect_Click(object sender, EventArgs e)
        {
            // 另一窗口保存订单后，旧选区已经不能代表屏幕上的金额。
            var orders = BusinessData.Orders(HttpContext.Session);
            if (Snapshot.Text != orders.Sum(o => o.Revision).ToString())
            {
                Review.SelectedCell = Array.Empty<string>();
                BindReview(orders, "订单已更新，请重新选择");
                return;
            }

            // 每块选区单独配对行列。合并所有行再合并所有列会把两块之间的订单也选进来。
            var selected = new HashSet<(string Sku, int Quarter)>();
            var ranges = Review.SelectedCellRanges;
            if (ranges != null)
            {
                foreach (var range in ranges)
                {
                    foreach (var sku in range.RowIDs)
                    {
                        for (int quarter = 1; quarter <= 4; quarter++)
                        {
                            if (range.ColumnIDs.Contains("Q" + quarter))
                            {
                                selected.Add((sku, quarter));
                            }
                        }
                    }
                }
            }

            var rows = orders
                .Where(o => selected.Contains((o.Sku, o.Quarter))).ToList();
            var caption = selected.Count == 0 ? "请先框选季度金额" : $"选区明细 · {selected.Count} 个金额";
            BindOrderLines(Details, HttpContext.Session, rows, caption);
        }

        protected void ResetReview_Click(object sender, EventArgs e)
        {
            Review.SelectedCell = Array.Empty<string>();
            BindReview(BusinessData.Orders(HttpContext.Session));
        }
    }
}
