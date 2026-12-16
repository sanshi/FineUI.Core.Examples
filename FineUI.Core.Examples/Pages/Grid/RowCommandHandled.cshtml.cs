using System;

namespace FineUI.Core.Examples.Pages.Grid
{
    public partial class RowCommandHandledModel : PageBase
    {
        private string trace;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = DataSourceUtil.GetDataTable();
                Grid1.DataBind();
            }
        }

        protected void Grid1_RowCommand(object sender, GridRowCommandEventArgs e)
        {
            trace = "统一事件";
            if (e.CommandName == "Mark")
            {
                // 本次操作已经完成，保留结果并跳过专用方法。普通返回仍会继续执行专用方法。
                e.Handled = true;
                labResult.Text = trace + "已处理";
            }
        }

        protected void Grid1_View(object sender, GridRowCommandEventArgs e)
        {
            labResult.Text = trace + " → 专用事件";
        }

        protected void Grid1_Mark(object sender, GridRowCommandEventArgs e)
        {
            labResult.Text = trace + " → 专用事件";
        }
    }
}
