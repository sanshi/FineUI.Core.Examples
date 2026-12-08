using System;

namespace FineUI.Core.Examples.Pages.Tree
{
    public partial class AutoHideExpandersModel : PageBase
    {
        protected void cbxAutoHide_CheckedChanged(object sender, EventArgs e)
        {
            Tree1.AutoHideExpanders = cbxAutoHide.Checked;
        }
    }
}
