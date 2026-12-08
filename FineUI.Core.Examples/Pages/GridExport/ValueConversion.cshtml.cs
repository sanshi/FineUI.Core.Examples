using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class ValueConversionModel : ExcelExamplePageBase
    {
        public async Task<IActionResult> OnPostDownloadAsync()
        {
            var exportColumns = ExcelExportColumns<DemoOrder>.Create(
                PhoneColumn(),
                ExcelColumn<DemoOrder>.Text("Status", GetDisplayName(nameof(DemoOrder.Status)), row => row.Approved ? "已完成" : "待审批"),
                ExcelColumn<DemoOrder>.Boolean("Approved", GetDisplayName(nameof(DemoOrder.Approved)), row => row.Approved),
                ExcelColumn<DemoOrder>.Text("ApprovalText", GetDisplayName(nameof(DemoOrder.ApprovalText)), row => row.ApprovalText));

            var rows = OrderRows();

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, exportColumns, options, HttpContext.RequestAborted);
        }
    }
}
