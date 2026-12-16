using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FineUI.Core.Examples
{
    // 标在页面模型上的 [CheckPower("View")] 由 Razor Pages 检查，首屏和回发均需通过。
    public sealed partial class CheckPowerAttribute : IAsyncPageFilter, IOrderedFilter
    {
        // 在 FineUI 初始化页面之前拒绝无权请求，避免先执行 Page_Load 再返回 403。
        public int Order => -10000;

        public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        {
            return Task.CompletedTask;
        }

        public async Task OnPageHandlerExecutionAsync(
            PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            if (!HasPower(context.HttpContext))
            {
                // 首次打开页面时直接用独立视图返回 403，保留原地址。回发仍返回纯文本，避免把整页 HTML 交给回发脚本。
                if (HttpMethods.IsGet(context.HttpContext.Request.Method))
                {
                    context.Result = new ViewResult
                    {
                        StatusCode = StatusCodes.Status403Forbidden,
                        ViewName = "/Pages/Shared/AccessDenied.cshtml"
                    };
                    return;
                }

                context.Result = new ContentResult
                {
                    StatusCode = StatusCodes.Status403Forbidden,
                    Content = "您无权访问此页面！",
                    ContentType = "text/plain; charset=utf-8"
                };
                return;
            }

            await next();
        }
    }
}
