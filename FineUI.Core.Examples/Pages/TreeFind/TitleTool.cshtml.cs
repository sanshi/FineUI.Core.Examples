using System;

namespace FineUI.Core.Examples.Pages.TreeFind
{
    public partial class TitleToolModel : PageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            // 通过标题栏调用查找时，页面没有常驻框，需要预先登记查找脚本。
            PageManager.Instance.RequireModules(ClientModule.TreeFind);
        }
    }
}
