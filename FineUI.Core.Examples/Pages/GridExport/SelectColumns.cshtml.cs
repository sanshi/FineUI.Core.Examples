using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class SelectColumnsModel : ExcelExamplePageBase
    {
        public IReadOnlyList<string> ColumnIds { get; } = new[] { "OrderNo", "CustomerName", "Amount", "CreatedAt" };

        public override IReadOnlyList<DemoOrder> Rows => OrderRows(count: PageSize).ToArray();

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] string[] columnIds)
        {
            // 按服务器登记的列校验请求。例如提交未登记的 InternalCost 时，即使它来自浏览器表单也会被拒绝。
            var profile = new ExcelProfile<DemoOrder>(new[]
            {
                OrderNoColumn(),
                CustomerColumn(),
                AmountColumn(),
                DateColumn()
            });
            if (!profile.TryResolveColumns(columnIds, out var exportColumns, out var message))
            {
                return BadDownloadRequest(message);
            }

            var rows = OrderRows(count: PageSize);

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, exportColumns, options, HttpContext.RequestAborted);
        }
    }
}
