using System;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class CellPasteRepeatModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = CellPasteData.CreateSchedule();
                Grid1.DataBind();
            }
        }
    }
}
