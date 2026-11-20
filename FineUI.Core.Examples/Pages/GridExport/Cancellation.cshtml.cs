using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class CancellationModel : ExcelExamplePageBase
    {
        public CancellationModel() : base("OrderNo", "CustomerName", "Amount")
        {
        }

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request, [FromForm] Guid downloadId)
        {
            if (request.Validate(ModelState, "current") is { } error)
            {
                return error;
            }

            var profile = new ExcelProfile<DemoOrder>(new[]
            {
                OrderNoColumn(),
                CustomerColumn(),
                AmountColumn(),
                DateColumn()
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            var rows = PageRows(ReadOrders(request.Customer, request.Sort, request.Variant), request.PageIndex);
            rows = ReadSlowly(rows, HttpContext.RequestAborted);

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            var result = await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
            if (result is FileStreamResult && downloadId != Guid.Empty)
            {
                // 附件由浏览器保存。文件生成后通知本次提交对应的页面恢复按钮。
                Response.Cookies.Append($"fineui-excel-{downloadId:N}", "1", new CookieOptions
                {
                    MaxAge = TimeSpan.FromMinutes(1),
                    Path = "/",
                    SameSite = SameSiteMode.Lax,
                    Secure = Request.IsHttps,
                });
            }

            return result;
        }

        private static IEnumerable<DemoOrder> ReadSlowly(IEnumerable<DemoOrder> rows, CancellationToken token)
        {
            foreach (DemoOrder row in rows)
            {
                // 让访问者有时间取消当前请求，且取消后不会继续读取下一行。
                if (token.WaitHandle.WaitOne(TimeSpan.FromMilliseconds(700)))
                {
                    token.ThrowIfCancellationRequested();
                }

                yield return row;
            }
        }
    }
}
