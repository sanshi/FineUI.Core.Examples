using System;

namespace FineUI.Core.Examples.Pages.Other.ClientCommand
{
    public partial class CloseWindowModel : PageBase
    {
        protected void Window1_Close(object sender, WindowCloseEventArgs e)
        {
            labResult.Text = String.IsNullOrEmpty(e.CloseArgument)
                ? "窗体已关闭"
                : "收到关闭参数：" + e.CloseArgument;
        }
    }
}
