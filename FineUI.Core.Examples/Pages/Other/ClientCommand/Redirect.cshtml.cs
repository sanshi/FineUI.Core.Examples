using System;

namespace FineUI.Core.Examples.Pages.Other.ClientCommand
{
    public partial class RedirectModel : PageBase
    {
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            var command = FineUI.Core.ClientCommand.Redirect("~/Other/ClientCommand/Execute");
            new Alert
            {
                Message = "即将打开命令示例",
                OkCommand = command
            }.Show();
        }
    }
}
