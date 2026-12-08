using FineUI.Core.Examples.Pages.GridCellMenu;
using System;

namespace FineUI.Core.Examples.Pages.GridRowHeader
{
    public partial class SelectPageCellsModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = CellMenuOrders.GetDispatchRows();
                Grid1.DataBind();
            }
        }
    }
}
