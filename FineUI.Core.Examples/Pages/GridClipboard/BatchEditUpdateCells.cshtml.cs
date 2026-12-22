using System;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class BatchEditUpdateCellsModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = new[]
                {
                    new { Id = "101", Product = "笔记本", Quantity = 5, UnitPrice = 12, Amount = 60 },
                    new { Id = "102", Product = "文件夹", Quantity = 2, UnitPrice = 8, Amount = 16 },
                    new { Id = "103", Product = "订书机", Quantity = 3, UnitPrice = 18, Amount = 54 },
                    new { Id = "104", Product = "中性笔", Quantity = 4, UnitPrice = 3, Amount = 12 }
                };
                Grid1.DataBind();
            }
        }
    }
}
