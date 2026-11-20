using System;

namespace FineUI.Core.Examples.Pages.Block
{
    public partial class FormModel : PageBase
    {
        protected void btnSubmitForm1_Click(object sender, EventArgs e)
        {
            ShowNotify("表单 1 验证并提交成功！");
        }

        protected void btnSubmitForm2_Click(object sender, EventArgs e)
        {
            ShowNotify("表单 2 验证并提交成功！");
        }

        protected void btnSubmitForm3_Click(object sender, EventArgs e)
        {
            ShowNotify("表单 3 验证并提交成功！");
        }
    }
}
