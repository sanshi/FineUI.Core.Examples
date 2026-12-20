using System;

namespace FineUI.Core.Examples.Pages.Other.Permission
{
    public partial class EventAuthorizationValidationModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 实际页面在 Page_Init 之前就会自动检查。单独验证错误类型，才能在本页展示异常和修正写法。
            try
            {
                RazorFormsEventAuthorization.ValidatePage(typeof(InvalidPage));
            }
            catch (InvalidOperationException error)
            {
                labException.Text = error.GetType().Name;
                labResult.Text = error.Message;
            }
        }

        private class InvalidPage
        {
            // 故意标在普通方法上。应将权限特性移到调用它的按钮事件上。
            [CheckPower("Save")]
            private void SaveDraft(string title)
            {
                // 保存草稿
            }
        }
    }
}
