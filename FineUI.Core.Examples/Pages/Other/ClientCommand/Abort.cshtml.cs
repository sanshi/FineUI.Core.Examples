using System;

namespace FineUI.Core.Examples.Pages.Other.ClientCommand
{
    public partial class AbortModel : PageBase
    {
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            // 先登记一次更新，便于验证中止回发后这段文字不会出现在页面上。
            labResult.Text = "正在提交";
            var command = FineUI.Core.ClientCommand.Notify("请重新选择记录");
            FineUI.Core.PageContext.AbortPage("记录已删除", command);
        }
    }
}
