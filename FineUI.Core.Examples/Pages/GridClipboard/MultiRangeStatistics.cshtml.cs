using System;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class MultiRangeStatisticsModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = CellRangeOrders.GetRows();
                Grid1.DataBind();
            }
        }
    }
}
