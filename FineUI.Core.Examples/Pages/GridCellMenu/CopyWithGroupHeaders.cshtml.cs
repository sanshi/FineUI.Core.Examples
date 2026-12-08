using System;

namespace FineUI.Core.Examples.Pages.GridCellMenu
{
    public partial class CopyWithGroupHeadersModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = CellMenuOrders.GetRows();
                Grid1.DataBind();
            }
        }
    }
}
