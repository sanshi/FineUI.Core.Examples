using FineUI.Core.Examples.Pages.GridClipboard;
using System;

namespace FineUI.Core.Examples.Pages.GridRowHeader
{
    public partial class AppendRowAndColumnRangesModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = CellRangeOrders.GetHeaderRows();
                Grid1.DataBind();
            }
        }
    }
}
