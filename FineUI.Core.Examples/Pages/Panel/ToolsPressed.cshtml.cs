using System;

namespace FineUI.Core.Examples.Pages.Panel
{
    public partial class ToolsPressedModel : PageBase
    {
        protected void toolPreview_Click(object sender, EventArgs e)
        {
            labResult.Text = toolPreview.Pressed ? "预览已开启" : "预览已关闭";
        }

        protected void btnRead_Click(object sender, EventArgs e)
        {
            labResult.Text = toolPreview.Pressed ? "读取结果：已按下" : "读取结果：未按下";
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            toolPreview.Pressed = false;
            labResult.Text = "预览已关闭";
        }
    }
}
