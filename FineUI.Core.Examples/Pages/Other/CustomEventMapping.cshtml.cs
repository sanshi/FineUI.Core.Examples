using System;

namespace FineUI.Core.Examples.Pages.Other
{
    public partial class CustomEventMappingModel : PageBase
    {
        protected void Page_Preview(object sender, CustomEventArgs e)
        {
            labResult.Text = "收到事件：" + e.EventName;
        }

        protected void Page_Check(object sender, CustomEventArgs e)
        {
            labResult.Text = "收到事件：" + e.EventName;
        }
    }
}
