using System;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class CellPasteValidationModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = CellPasteData.CreateInventory();
                Grid1.DataBind();
            }
        }
    }
}
