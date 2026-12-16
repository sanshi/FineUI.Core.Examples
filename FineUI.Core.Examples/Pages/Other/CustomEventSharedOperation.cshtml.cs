using System;

namespace FineUI.Core.Examples.Pages.Other
{
    public partial class CustomEventSharedOperationModel : PageBase
    {
        // 按回车和点击按钮是两个回发入口。两个入口各自检查权限，再调用同一个普通方法。
        [CheckPower("Preview")]
        protected void tbxTitle_Enter(object sender, CustomEventArgs e)
        {
            Preview("回车");
        }

        [CheckPower("Preview")]
        protected void btnPreview_Click(object sender, EventArgs e)
        {
            Preview("按钮");
        }

        private void Preview(string source)
        {
            string title = tbxTitle.Text.Trim();
            labResult.Text = title.Length == 0 ? "请输入标题" : $"{source}预览：{title}";
        }
    }
}
