using System;

namespace FineUI.Core.Examples.Pages.Other.ClientCommand
{
    public partial class EditorModel : PageBase
    {
        protected void btnSave_Click(object sender, EventArgs e)
        {
            var command = ActiveWindow.HidePostBackCommand("saved");
            new Alert
            {
                Message = "保存成功",
                Target = Target.Top,
                OkCommand = command
            }.Show();
        }
    }
}
