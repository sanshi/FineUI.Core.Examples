using System;

namespace FineUI.Core.Examples.Pages.GridFind
{
    public partial class TitleToolModel : PageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            // 表格中没有常驻查找框，预先加载打开浮动查找条所需的脚本。
            PageManager.Instance.RequireModules(ClientModule.GridFind);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = DataSourceUtil.GetDataTable();
                Grid1.DataBind();
            }
        }
    }
}
