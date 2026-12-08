using FineUI.Core.Examples.Pages.GridCellMenu;
using System;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class SelectColumnModel : PageBase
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
