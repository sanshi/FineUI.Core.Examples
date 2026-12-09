using System;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class SelectColumnByHeaderModel : PageBase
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
