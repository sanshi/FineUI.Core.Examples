using System;

namespace FineUI.Core.Examples.Pages.Other.ClientCommand
{
    public partial class ExecuteModel : PageBase
    {
        protected void btnCreate_Click(object sender, EventArgs e)
        {
            // 只创建动作，不登记到本次响应，因此用户只会看到结果区的变化。
            var command = FineUI.Core.ClientCommand.Notify("草稿已保存", MessageBoxKind.Success);
            labResult.Text = "已创建通知命令";
        }

        protected void btnExecute_Click(object sender, EventArgs e)
        {
            var command = FineUI.Core.ClientCommand.Notify("草稿已保存", MessageBoxKind.Success);
            FineUI.Core.PageContext.Execute(command);
            labResult.Text = "已登记通知命令";
        }
    }
}
