using System;

namespace FineUI.Core.Examples.Pages.Form
{
    public partial class CheckBoxListItemRendererModel : PageBase
    {
        protected void btnReadSelection_Click(object sender, EventArgs e)
        {
            string value = string.Join(", ", cblPackages.SelectedValueArray);
            labResult.Text = "选中值：" + (string.IsNullOrEmpty(value) ? "无" : value);
        }
    }
}
