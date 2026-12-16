using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace FineUI.Core.Examples
{
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class AuditPowerAttribute : RazorFormsEventAuthorizeAttribute
    {
        internal const string LastDenialKey = "AuthorizationAudit.LastDenial";
        private readonly string name;

        public AuditPowerAttribute(string name)
        {
            this.name = name;
        }

        public override Task<bool> AuthorizeAsync(HttpContext context)
        {
            // 固定模拟无删除权限的账号，便于对比同一权限在两个入口的记录。
            return Task.FromResult(false);
        }

        public override Task<ClientCommand> OnAuthorizationFailedAsync(EventAuthorizationFailedContext context)
        {
            string page = context.PageType.Name;
            string method = context.HandlerMethod.Name;
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<AuditPowerAttribute>>();
            logger.LogWarning("拒绝操作，权限 {Power}，事件 {Page}.{Method}", name, page, method);

            // 仅供本示例回看，将最近一条记录另存到当前会话。正式系统的内部日志应限制读取权限。
            context.HttpContext.Session.SetString(LastDenialKey, $"{name} · {page}.{method}");
            return Task.FromResult(ClientCommand.Empty);
        }
    }
}
