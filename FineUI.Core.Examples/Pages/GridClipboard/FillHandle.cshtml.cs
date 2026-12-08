using System;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class FillHandleModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = FillScheduleData.GetRows();
                Grid1.DataBind();
            }
        }
    }
}
