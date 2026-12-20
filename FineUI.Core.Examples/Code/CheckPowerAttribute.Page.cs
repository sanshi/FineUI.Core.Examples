using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FineUI.Core.Examples
{
    // 页面类上的 [CheckPower("View")] 在首次访问和每次回发时检查页面访问权限。
    public sealed partial class CheckPowerAttribute : IAsyncPageFilter, IOrderedFilter
    {
        // 在 FineUI 初始化页面之前拒绝无权请求，避免执行 Page_Load。
        public int Order => -10000;

        public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        {
            return Task.CompletedTask;
        }

        public async Task OnPageHandlerExecutionAsync(
            PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            if (HasPower(context.HttpContext))
            {
                await next();
                return;
            }

            // 首次访问跳转到独立页面，回发只返回警告，避免丢失用户正在编辑的内容。
            string method = context.HttpContext.Request.Method;
            if (HttpMethods.IsGet(method))
            {
                context.Result = new LocalRedirectResult("~/Other/Permission/AccessDenied");
            }
            else if (HttpMethods.IsPost(method) && UIHelper.IsFineUIAjaxPostBack())
            {
                PageContext.Execute(ClientCommand.Alert("您已无权访问此页面，请联系管理员。", MessageBoxKind.Warning));
                context.Result = UIHelper.Result(checkModelState: false);
            }
            else
            {
                context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
            }
        }
    }
}
