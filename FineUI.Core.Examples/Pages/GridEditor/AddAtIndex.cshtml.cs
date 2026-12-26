using System;

namespace FineUI.Core.Examples.Pages.GridEditor
{
    public partial class AddAtIndexModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = new[]
                {
                    new { Id = "M01", Name = "控制柜", Quantity = 1 },
                    new { Id = "M02", Name = "变频器", Quantity = 2 },
                    new { Id = "M03", Name = "传感器", Quantity = 4 }
                };
                Grid1.DataBind();
            }
        }
    }
}
