using System.Data;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public static class CellRangeOrders
    {
        /// <summary>订单按处理顺序排列，选择第一行到第三行时，中间的 118 号订单也在选区内。</summary>
        public static DataTable GetRows()
        {
            var orders = new DataTable();
            orders.Columns.Add("Id", typeof(string));
            orders.Columns.Add("Code", typeof(string));
            orders.Columns.Add("Quantity", typeof(int));
            orders.Columns.Add("Amount", typeof(decimal));
            orders.Columns.Add("Remark", typeof(string));
            orders.Columns.Add("Warehouse", typeof(string));

            orders.Rows.Add("105", "00105", 2, 1234.50m, "分批发货", "上海仓");
            orders.Rows.Add("118", "00118", 3, 0.00m, "", "苏州仓");
            orders.Rows.Add("109", "00109", 1, 240.00m, "自提", "杭州仓");
            orders.Rows.Add("151", "00151", 6, 390.00m, "优先发货", "南京仓");
            orders.Rows.Add("153", "00153", 4, 268.50m, "工作日收货", "杭州仓");
            orders.Rows.Add("157", "00157", 8, 640.00m, "送货前电话联系", "上海仓");
            orders.Rows.Add("163", "00163", 2, 98.00m, "合并发货", "苏州仓");
            orders.Rows.Add("168", "00168", 5, 560.00m, "分两箱装", "南京仓");
            return orders;
        }

        /// <summary>待报价的订单没有数量和金额，框选这一行时保留格数，空值不参与平均值计算。</summary>
        public static DataTable GetStatisticsRows()
        {
            var orders = GetRows();
            var pendingQuote = orders.NewRow();
            pendingQuote.ItemArray = new object[] { "142", "00142", System.DBNull.Value, System.DBNull.Value, "待报价", "杭州仓" };
            orders.Rows.InsertAt(pendingQuote, 3);
            return orders;
        }
    }
}
