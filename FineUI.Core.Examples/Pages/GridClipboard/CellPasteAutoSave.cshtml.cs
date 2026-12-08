using System;
using System.Data;
using Newtonsoft.Json.Linq;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class CellPasteAutoSaveModel : PageBase
    {
        private const string SessionKey = "GridClipboard.CellPaste.Orders";
        private static readonly string[] EditableFields = { "Code", "Quantity", "Amount", "Remark" };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = GetOrders();
                Grid1.DataBind();
            }
        }

        private DataTable GetOrders()
        {
            var saved = HttpContext.Session.GetObject<DataTable>(SessionKey);
            if (saved != null)
            {
                return saved;
            }

            return CellPasteData.CreateOrders();
        }

        protected void Grid1_AfterEdit(object sender, EventArgs e)
        {
            var changes = Grid1.GetModifiedData();
            var orders = GetOrders().Copy();
            orders.PrimaryKey = new[] { orders.Columns["Id"] };
            int orderCount = 0;
            int cellCount = 0;

            // 按稳定的订单 ID 保存本次带回的字段，未修改的列继续使用原值。
            foreach (JObject change in changes)
            {
                var order = orders.Rows.Find(change.Value<string>("id"));
                var values = change["values"] as JObject;
                if (order == null || values == null || change.Value<string>("status") != "modified")
                {
                    continue;
                }

                foreach (string field in EditableFields)
                {
                    JToken value;
                    if (values.TryGetValue(field, out value))
                    {
                        order[field] = value.ToObject(orders.Columns[field].DataType);
                        cellCount++;
                    }
                }
                orderCount++;
            }

            HttpContext.Session.SetObject(SessionKey, orders);
            Grid1.DataSource = orders;
            Grid1.DataBind();
            labResult.Text = string.Format("保存结果：已保存 {0} 笔订单、{1} 个单元格。", orderCount, cellCount);
        }
    }
}
