using System;

namespace FineUI.Core.Examples.Pages.Form
{
    public partial class TriggerBoxBlurModel : PageBase
    {
        protected void Search(object sender, EventArgs e)
        {
            ShowSearchResult(TriggerBox1.Text);
        }

        protected void tbxNamed_Search(object sender, EventArgs e)
        {
            ShowSearchResult(tbxNamed.Text);
        }

        private void ShowSearchResult(string text)
        {
            var keyword = text?.Trim();
            ShowNotify(string.IsNullOrEmpty(keyword) ? "取消搜索！" : "在关键词“" + keyword + "”中搜索");
        }
    }
}
