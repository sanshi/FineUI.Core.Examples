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
            var allowedColumns = new[]
            {
                OrderNoColumn(),
                ExcelColumn<DemoOrder>.Number("Chinese", GetDisplayName(nameof(DemoOrder.Chinese)), row => row.Chinese, null, scores, details),
                ExcelColumn<DemoOrder>.Number("Math", GetDisplayName(nameof(DemoOrder.Math)), row => row.Math, null, scores, details),
                ExcelColumn<DemoOrder>.Number("Total", GetDisplayName(nameof(DemoOrder.Total)), row => row.Total, null, scores)
            };

            if (!ExcelExportColumns<DemoOrder>.TrySelect(allowedColumns, columnIds, out var exportColumns, out var message))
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
