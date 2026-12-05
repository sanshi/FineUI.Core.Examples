using System.Collections.Generic;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class SelectColumnsModel : ExcelExamplePageBase
    {
        public SelectColumnsModel() : base("OrderNo", "CustomerName", "Amount", "CreatedAt")
        {
        }

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "current", "all") is { } error)
            {
                return error;
            }

            // 按服务器登记的列校验请求。例如提交未登记的 InternalCost 时，即使它来自浏览器表单也会被拒绝。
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

            var rows = ReadOrders(request.Customer, request.Sort, request.Variant);
            if (request.Scope == "current")
            {
                rows = PageRows(rows, request.PageIndex);
            }

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }

        protected override IEnumerable<DemoOrder> ReadOrders(string customer, string sort, string variant) =>
            OrderRows(customer, sort, FullOrderCount(customer));
    }
}
