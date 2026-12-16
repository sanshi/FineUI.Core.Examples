using System;

namespace FineUI.Core.Examples.Pages.Grid
{
    public partial class RowCommandClickModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = DataSourceUtil.GetDataTable();
                Grid1.DataBind();
            }
        }

        protected void Grid1_View(object sender, GridRowCommandEventArgs e)
        {
            labResult.Text = "查看行 ID " + e.RowID;
        }

        protected void Grid1_Mark(object sender, GridRowCommandEventArgs e)
        {
            labResult.Text = "标记行 ID " + e.RowID;
        }
    }
}
