using System.Collections.Generic;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class CurrentPageAndAllModel : ExcelExamplePageBase
    {
        public CurrentPageAndAllModel() : base("OrderNo", "CustomerName", "Amount", "CreatedAt")
        {
        }

        public override int PageIndex => ReadPageIndex();

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "current", "all") is { } error)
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

            // 两个按钮共用查询和列规则，只有“导出当前页”会截取本页记录。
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
