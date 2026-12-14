using System;

namespace FineUI.Core.Examples.Pages.Form
{
    public partial class TwinTriggerBoxBlurModel : PageBase
    {
        protected void Search(object sender, EventArgs e)
        {
            var keyword = TwinTriggerBox1.Text?.Trim();
            // 删除全部文字后失焦也会执行第二个按钮，此时应取消上次搜索。
            if (string.IsNullOrEmpty(keyword))
            {
                CancelSearch(sender, e);
                return;
            }

            TwinTriggerBox1.ShowTrigger1 = true;
            ShowNotify("在关键词“" + keyword + "”中搜索");
        }

        protected void CancelSearch(object sender, EventArgs e)
        {
            TwinTriggerBox1.Text = "";
            TwinTriggerBox1.ShowTrigger1 = false;
            ShowNotify("取消搜索！");
        }
    }
}
