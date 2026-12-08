using System.Text;
using System;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class MultiRangePostbackModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = CellRangeOrders.GetRows();
                Grid1.DataBind();
            }
        }

        protected void btnReadSelection_Click(object sender, EventArgs e)
        {
            var ranges = Grid1.SelectedCellRanges;
            var current = Grid1.SelectedCell;
            var result = new StringBuilder();
            if (ranges == null || ranges.Length == 0 || current == null || current.Length != 2)
            {
                result.Append("尚未选择单元格。");
            }
            else
            {
                // 每块的行数和列数可以不同，例如先复核两笔订单的数量和金额，再单独复核第三笔的备注。
                result.Append("活动格：").Append(string.Join(" / ", current)).Append("。");
                for (int i = 0; i < ranges.Length; i++)
                {
                    var range = ranges[i];
                    result.Append("第 ").Append(i + 1).Append(" 块：行 ").Append(string.Join("、", range.RowIDs))
                        .Append("；列 ").Append(string.Join("、", range.ColumnIDs)).Append("。");
                }
            }

            labResult.Text = "读取结果：" + result;
        }
    }
}
