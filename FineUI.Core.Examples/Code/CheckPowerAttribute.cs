using System;
using Microsoft.AspNetCore.Http;

namespace FineUI.Core.Examples
{
    // 页面和事件共用同一个特性。比如 [CheckPower("View")] 限制页面访问，[CheckPower("Publish")] 限制发布操作。
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed partial class CheckPowerAttribute
    {
        private readonly string name;

        public CheckPowerAttribute(string name)
        {
            this.name = name;
        }

        // 示例账号能查看页面和预览草稿。访客链接只会减少权限，实际项目应从服务器读取登录账号的权限。
        private bool HasPower(HttpContext context)
        {
            if (context.Request.Query["guest"] == "1")
            {
                return false;
            }

            return name == "View" || name == "Preview";
        }
    }
}
