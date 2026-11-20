using System.Linq;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class NativeInputsModel : ExcelExamplePageBase
    {
        public NativeInputsModel() : base("OrderNo", "Quantity")
        {
        }

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "current") is { } error)
            {
                return error;
            }

            var profile = new ExcelProfile<DemoOrder>(new[]
            {
                OrderNoColumn(),
                ExcelColumn<DemoOrder>.Number("Quantity", "数量", row => row.Quantity)
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            var current = PageRows(ReadOrders(request.Customer, request.Sort, request.Variant), request.PageIndex).ToArray();
            if (!ValidEdits(current, request.Inputs)
                || request.Inputs.Values.Any(value => decimal.Truncate(value) != value))
            {
                return DemoRequest.Error("存在不属于本页或超出范围的编辑值。");
            }
            // 只将本次输入合并进导出数据，示例数据源继续保留原值。
            var rows = current.Select(row => request.Inputs.TryGetValue(row.Id, out decimal value)
                ? row with { Quantity = (int)value }
                : row);

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }
    }
}
