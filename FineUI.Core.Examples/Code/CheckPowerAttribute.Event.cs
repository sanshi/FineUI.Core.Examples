using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace FineUI.Core.Examples
{
    // 标在回发事件上的 [CheckPower("Publish")] 由 FineUI 在调用事件前检查。
    public sealed partial class CheckPowerAttribute : RazorFormsEventAuthorizeAttribute
    {
        // 返回 false 时，FineUI 提示无权操作，当前页面仍可继续使用。
        public override Task<bool> AuthorizeAsync(HttpContext context)
        {
            return Task.FromResult(HasPower(context));
        }
    }
}
