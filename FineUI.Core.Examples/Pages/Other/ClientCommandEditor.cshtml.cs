using System;

namespace FineUI.Core.Examples.Pages.Other
{
    public partial class ClientCommandEditorModel : PageBase
    {
        protected void btnSave_Click(object sender, EventArgs e)
        {
            ClientCommand command = ActiveWindow.HidePostBackCommand("saved");
            new Alert
            {
                Message = "保存成功",
                Target = Target.Top,
                OkCommand = command
            }.Show();
        }
    }
}
