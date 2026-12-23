using System;

namespace FineUI.Core.Examples.Pages.TreeQuickFilter
{
    public partial class ExternalInstantModel : PageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            // 树内没有声明过滤框，先为外部输入框调用 setQuickFilterText() 准备过滤脚本。
            PageManager.Instance.RequireModules(ClientModule.TreeQuickFilter);
        }
    }
}
