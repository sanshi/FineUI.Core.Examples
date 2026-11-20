using System.Linq;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class RowDoubleClickModel : ExcelExamplePageBase
    {
        public RowDoubleClickModel() : base("OrderNo", "CustomerName", "Amount")
        {
        }

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "row") is { } error)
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

            // 用提交的行 ID 在当前客户的记录中查找，其他客户的行不会被导出。
            DemoOrder row = ReadOrders(request.Customer, request.Sort, request.Variant).SingleOrDefault(row => row.Id == request.RowId);
            if (row == null)
            {
                return NotFound();
            }
            var rows = new[] { row };

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }
    }
}
