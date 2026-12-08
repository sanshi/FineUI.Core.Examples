using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class QueryStateModel : ExcelExamplePageBase
    {
        public string Customer => Request.Query["customer"] == "C002" ? "C002" : "C001";

        public override IReadOnlyList<DemoOrder> Rows => PageRows(ReadOrders(Customer), 0).ToArray();

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] string customer)
        {
            if (customer is not ("C001" or "C002"))
            {
                return BadDownloadRequest("请选择要导出的客户。");
            }

            var exportColumns = ExcelExportColumns<DemoOrder>.Create(
                OrderNoColumn(),
                CustomerColumn(),
                AmountColumn(),
                ExcelColumn<DemoOrder>.Text("Status", GetDisplayName(nameof(DemoOrder.Status)), row => row.Status));

            var rows = ReadOrders(customer);

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, exportColumns, options, HttpContext.RequestAborted);
        }

        private static IEnumerable<DemoOrder> ReadOrders(string customer) =>
            OrderRows(customer, FullOrderCount(customer), tiedAmounts: 3)
                .Where(row => row.Status == "待审批")
                .OrderByDescending(row => row.Amount)
                .ThenBy(row => row.Id);
    }
}
