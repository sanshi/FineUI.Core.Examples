using System;
using System.Data;

namespace FineUI.Core.Examples.Pages.Grid
{
    public partial class SummaryEmptyValuesModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            var orders = new DataTable();
            orders.Columns.Add("OrderNo", typeof(string));
            orders.Columns.Add("Quantity", typeof(int));
            orders.Columns.Add("Received", typeof(int));
            orders.Columns.Add("Returned", typeof(int));

            // 空白表示尚未填报。第一笔订单已确认到货数量为 0，所以这一格参与平均。
            orders.Rows.Add("A001", 10, 0, DBNull.Value);
            orders.Rows.Add("A002", DBNull.Value, DBNull.Value, DBNull.Value);
            orders.Rows.Add("A003", 20, DBNull.Value, DBNull.Value);
            orders.Rows.Add("A004", 0, DBNull.Value, DBNull.Value);

            Grid1.DataSource = orders;
            Grid1.DataBind();
        }
    }
}
