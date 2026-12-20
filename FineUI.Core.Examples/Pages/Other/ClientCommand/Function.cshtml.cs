using System;

namespace FineUI.Core.Examples.Pages.Other.ClientCommand
{
    public partial class FunctionModel : PageBase
    {
        protected void btnRead_Click(object sender, EventArgs e)
        {
            // 函数名固定，标题中的引号和 & 都是普通数据，无需自行拼接脚本。
            var command = FineUI.Core.ClientCommand.InvokeFunction("showTitle", 7, "研发组的 ‘A&B’ 计划");
            new Alert
            {
                Message = "已读取标题",
                OkCommand = command
            }.Show();
        }
    }
}
