using System.Collections.Generic;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class GroupHeadersModel : ExcelExamplePageBase
    {
        public IReadOnlyList<string> ColumnIds { get; } = new[] { "OrderNo", "Chinese", "Math", "Total" };

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] string[] columnIds)
        {
            var scores = new ExcelHeaderGroup("Scores", "成绩");
            var details = new ExcelHeaderGroup("Details", "单科");
            var profile = new ExcelProfile<DemoOrder>(new[]
            {
                OrderNoColumn(),
                ExcelColumn<DemoOrder>.Number("Chinese", "语文", row => 91, null, scores, details),
                ExcelColumn<DemoOrder>.Number("Math", "数学", row => 89, null, scores, details),
                ExcelColumn<DemoOrder>.Number("Total", "总分", row => 180, null, scores)
            });
            if (!profile.TryResolve(columnIds, out var exportColumns, out var message))
            {
                return BadDownloadRequest(message);
            }

            var rows = OrderRows();

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.ClosedXml,
                FileName = "订单-ClosedXML.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, exportColumns, options, HttpContext.RequestAborted);
        }
    }
}
