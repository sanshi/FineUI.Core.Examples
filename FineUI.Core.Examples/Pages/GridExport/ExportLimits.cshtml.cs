using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class ExportLimitsModel : ExcelExamplePageBase
    {
        public ExportLimitsModel() : base("OrderNo", "CustomerName", "Amount")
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
                CustomerColumn(),
                AmountColumn(),
                DateColumn()
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            var rows = PageRows(ReadOrders(request.Customer, request.Sort, request.Variant), request.PageIndex);

            var defaults = new ExcelExportOptions();
            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx",
                MaxRows = request.Variant == "rows" ? 2 : defaults.MaxRows,
                MaxFileBytes = request.Variant == "bytes" ? 200 : defaults.MaxFileBytes
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }
    }
}
