using System;

namespace FineUI.Core.Examples.Pages.Form
{
    public partial class RadioButtonListItemRendererModel : PageBase
    {
        protected void btnReadSelection_Click(object sender, EventArgs e)
        {
            string value = rblDelivery.SelectedValue;
            labResult.Text = "选中值：" + (string.IsNullOrEmpty(value) ? "无" : value);
        }
    }
}
