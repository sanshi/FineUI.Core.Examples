using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace FineUI.Core.Examples.Pages.Other
{
    public partial class EventAuthorizationValidationModel : PageBase
    {
        protected void btnValidate_Click(object sender, EventArgs e)
        {
            try
            {
                RazorFormsEventAuthorization.ValidatePage(typeof(InvalidPage));
            }
            catch (InvalidOperationException error)
            {
                labResult.Text = error.Message;
            }
        }

        // 单独检查错误写法，避免当前示例页面初始化失败。应将权限声明移到触发保存的后台事件。
        private class InvalidPage
        {
            [CheckPower("Save")]
            public void SaveDraft(string title)
            {
            }
        }

        // 示例账号只有预览权限。实际应用应根据当前登录用户和权限服务判断。
        private sealed class CheckPowerAttribute : RazorFormsEventAuthorizeAttribute
        {
            private readonly string name;

            public CheckPowerAttribute(string name)
            {
                this.name = name;
            }

            public override Task<bool> AuthorizeAsync(HttpContext context)
            {
                return Task.FromResult(name == "Preview");
            }
        }
    }
}
