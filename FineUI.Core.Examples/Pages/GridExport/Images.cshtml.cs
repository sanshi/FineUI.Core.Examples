using System.Collections.Generic;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class ImagesModel : ExcelExamplePageBase
    {
        public IReadOnlyList<string> ColumnIds { get; } = new[] { "OrderNo", "Picture" };

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] string engine, [FromForm] string[] columnIds)
        {
            if (engine is not ("miniexcel" or "closedxml"))
            {
                return BadDownloadRequest("请选择 MiniExcel 或 ClosedXML。");
            }
            ExcelEngine exportEngine = engine == "closedxml" ? ExcelEngine.ClosedXml : ExcelEngine.MiniExcel;

            byte[] picture = System.IO.File.ReadAllBytes(ResourcePath(HttpContext, $"res/images/16/{DemoOrder.PictureGroup}.png"));
            var allowedColumns = new[]
            {
                OrderNoColumn(),
                ExcelColumn<DemoOrder>.Picture("Picture", GetDisplayName(nameof(DemoOrder.Picture)), row => picture)
            };

            if (!ExcelExportColumns<DemoOrder>.TrySelect(allowedColumns, columnIds, out var exportColumns, out var message))
            {
                return BadDownloadRequest(message);
            }

            var rows = OrderRows();

            var options = new ExcelExportOptions
            {
                Engine = exportEngine,
                FileName = exportEngine == ExcelEngine.ClosedXml ? "订单-ClosedXML.xlsx" : "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, exportColumns, options, HttpContext.RequestAborted);
        }
    }
}
