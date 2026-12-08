using System;

namespace FineUI.Core.Examples.Pages.AutoColumn
{
    public partial class NestedResponsiveFormModel : PageBase
    {
        protected void btnSubmitForm1_Click(object sender, EventArgs e)
        {
            ShowNotify("表单 1 验证通过。");
        }

        protected void btnSubmitForm2_Click(object sender, EventArgs e)
        {
            ShowNotify("表单 2 验证通过。");
        }

        protected void btnSubmitForm3_Click(object sender, EventArgs e)
        {
            ShowNotify("表单 3 验证通过。");
        }
    }
}
