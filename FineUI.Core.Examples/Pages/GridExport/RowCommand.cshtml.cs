using System.Linq;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class RowCommandModel : ExcelExamplePageBase
    {
        public async Task<IActionResult> OnPostDownloadAsync([FromForm] int rowId)
        {
            if (!ModelState.IsValid || rowId <= 0)
            {
                return BadDownloadRequest("请指定要导出的行。");
            }

            var exportColumns = ExcelExportColumns<DemoOrder>.Create(
                OrderNoColumn(),
                CustomerColumn(),
                AmountColumn());

            // 按行 ID 在本页的数据范围内查找。例如点击第二行会提交 2，下载只包含这条记录。
            DemoOrder row = OrderRows().SingleOrDefault(row => row.Id == rowId);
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
            return await ExcelExporter.ExportAsync(rows, exportColumns, options, HttpContext.RequestAborted);
        }
    }
}
