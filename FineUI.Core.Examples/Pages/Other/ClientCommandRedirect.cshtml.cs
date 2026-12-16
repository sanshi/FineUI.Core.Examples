using System;

namespace FineUI.Core.Examples.Pages.Other
{
    public partial class ClientCommandRedirectModel : PageBase
    {
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            ClientCommand command = ClientCommand.Redirect("~/Other/ClientCommandExecute");
            new Alert
            {
                Message = "即将打开命令示例",
                OkCommand = command
            }.Show();
        }
    }
}
