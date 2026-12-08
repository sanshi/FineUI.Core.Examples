using System;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class SelectionMessageRendererModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = CellRangeOrders.GetStatisticsRows();
                Grid1.DataBind();
            }
        }
    }
}
