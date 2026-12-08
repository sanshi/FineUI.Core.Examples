using System;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class CellPasteFromExcelModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = CellPasteData.CreateOrders();
                Grid1.DataBind();
            }
        }
    }
}
