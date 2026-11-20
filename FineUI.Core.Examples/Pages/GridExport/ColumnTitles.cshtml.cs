using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class ColumnTitlesModel : ExcelExamplePageBase
    {
        public ColumnTitlesModel() : base("OrderNo", "CustomerName", "Amount", "CreatedAt")
        {
        }

        public override string Variant => Request.Query["variant"] == "tax" ? "tax" : string.Empty;

        public override string ColumnTitle(string id) =>
            id == "Amount" ? AmountTitle(Variant) : base.ColumnTitle(id);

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
                AmountColumn(AmountTitle(request.Variant)),
                DateColumn()
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            var rows = PageRows(ReadOrders(request.Customer, request.Sort, request.Variant), request.PageIndex);

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }

        private static string AmountTitle(string variant) =>
            variant == "tax" ? "含税金额" : "订单金额";
    }
}
