using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace FineUI.Core.Examples
{
    // 只演示拒绝操作后的提示方式，不改变入门示例的 CheckPower。
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class OperationPowerAttribute : RazorFormsEventAuthorizeAttribute
    {
        private readonly string name;

        public OperationPowerAttribute(string name)
        {
            this.name = name;
        }

        public override Task<bool> AuthorizeAsync(HttpContext context)
        {
            // 模拟没有预览、发布或导出权限的账号。实际应用在这里查询当前账号的权限。
            return Task.FromResult(false);
        }

        public override Task<ClientCommand> OnAuthorizationFailedAsync(EventAuthorizationFailedContext context)
        {
            // 只返回希望浏览器执行的动作，FineUI 负责中止回发，丢弃其它更新。
            ClientCommand command = name switch
            {
                "Preview" => ClientCommand.Alert("您没有预览权限。", MessageBoxKind.Warning),
                "Publish" => ClientCommand.Alert(new Alert
                {
                    Title = "无法发布",
                    Message = "请联系管理员申请编辑权限。",
                    MessageBoxKind = MessageBoxKind.Warning
                }),
                "Export" => ClientCommand.Redirect("~/content/other/authorization-feedback/operation-denied.html"),
                _ => ClientCommand.Alert("您无权进行此操作！", MessageBoxKind.Warning)
            };
            return Task.FromResult(command);
        }
    }
}
