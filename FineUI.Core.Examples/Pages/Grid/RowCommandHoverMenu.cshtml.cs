using System;

namespace FineUI.Core.Examples.Pages.Grid
{
    public partial class RowCommandHoverMenuModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = new[]
                {
                    new { Id = "M01", Name = "密封圈", Quantity = 12, Review = "草稿", Remark = "" },
                    new { Id = "M02", Name = "双螺杆失重式喂料机用高精度不锈钢称重模块", Quantity = 0, Review = "已复核", Remark = "" },
                    new { Id = "M03", Name = "伺服电机", Quantity = 2, Review = "已归档", Remark = "" }
                };
                Grid1.DataBind();
            }
        }
    }
}
