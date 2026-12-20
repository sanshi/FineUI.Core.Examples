using System;

namespace FineUI.Core.Examples.Pages.Other.Permission
{
    public partial class AuthorizationFeedbackModel : PageBase
    {
        [OperationPower("Preview")]
        protected void btnPreview_Click(object sender, EventArgs e)
        {
            labResult.Text = "预览事件已执行";
        }

        [OperationPower("Publish")]
        protected void btnPublish_Click(object sender, EventArgs e)
        {
            labResult.Text = "发布事件已执行";
        }

        [OperationPower("Export")]
        protected void btnExport_Click(object sender, EventArgs e)
        {
            labResult.Text = "导出事件已执行";
        }
    }
}
