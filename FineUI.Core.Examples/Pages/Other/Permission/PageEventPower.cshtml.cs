using System;

namespace FineUI.Core.Examples.Pages.Other.Permission
{
    [CheckPower("View")]
    public partial class PageEventPowerModel : PageBase
    {
        [CheckPower("Preview")]
        protected void btnPreview_Click(object sender, EventArgs e)
        {
            labResult.Text = "预览事件已执行";
        }

        [CheckPower("Publish")]
        protected void btnPublish_Click(object sender, EventArgs e)
        {
            labResult.Text = "发布事件已执行";
        }
    }
}
