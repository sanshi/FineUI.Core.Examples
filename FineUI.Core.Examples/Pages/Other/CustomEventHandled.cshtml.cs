using System;

namespace FineUI.Core.Examples.Pages.Other
{
    public partial class CustomEventHandledModel : PageBase
    {
        private string trace;

        protected void Page_CustomEvent(object sender, CustomEventArgs e)
        {
            trace = "统一事件";
            if (e.EventName == "Page_Check")
            {
                // 本次操作已经完成，保留结果并跳过专用方法。普通返回仍会继续执行专用方法。
                e.Handled = true;
                labResult.Text = trace + "已处理";
            }
        }

        protected void Page_Preview(object sender, CustomEventArgs e)
        {
            labResult.Text = trace + " → 专用事件";
        }

        protected void Page_Check(object sender, CustomEventArgs e)
        {
            labResult.Text = trace + " → 专用事件";
        }
    }
}
