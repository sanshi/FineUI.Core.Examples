using System;

namespace FineUI.Core.Examples.Pages.Form
{
    public partial class TriggerBoxBlurModel : PageBase
    {
        protected void Search(object sender, EventArgs e)
        {
            var keyword = TriggerBox1.Text?.Trim();
            ShowNotify(string.IsNullOrEmpty(keyword) ? "取消搜索！" : "在关键词“" + keyword + "”中搜索");
        }
    }
}
