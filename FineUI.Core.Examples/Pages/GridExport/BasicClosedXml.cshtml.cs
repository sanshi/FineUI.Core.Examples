using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class BasicClosedXmlModel : ExcelExamplePageBase
    {
        public BasicClosedXmlModel() : base("OrderNo", "CustomerName", "Amount", "CreatedAt")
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

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.ClosedXml,
                FileName = "订单-ClosedXML.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }
    }
}
