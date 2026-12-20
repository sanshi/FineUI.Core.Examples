using System;

namespace FineUI.Core.Examples.Pages.Other.Permission
{
    public partial class EventPowerModel : PageBase
    {
        // 示例账号可以预览，不能发布。两个按钮都可点击，以便观察后台事件的权限检查。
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
