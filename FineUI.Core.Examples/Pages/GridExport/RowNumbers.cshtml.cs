using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class RowNumbersModel : ExcelExamplePageBase
    {
        public RowNumbersModel() : base("Sequence", "OrderNo")
        {
        }

        public override int PageIndex => ReadPageIndex();

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "current") is { } error)
            {
                return error;
            }

            var profile = new ExcelProfile<DemoOrder>(new[]
            {
                ExcelColumn<DemoOrder>.Number("Sequence", "序号", row => row.Sequence),
                OrderNoColumn()
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            var rows = PageRows(ReadOrders(request.Customer, request.Sort, request.Variant), request.PageIndex);
            int start = request.Variant == "query" ? request.PageIndex * PageSize : 0;
            rows = NumberRows(rows, start);

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }

        protected override IEnumerable<DemoOrder> ReadOrders(string customer, string sort, string variant) =>
            OrderRows(customer, sort, FullOrderCount(customer));

        public override IReadOnlyList<DemoOrder> Rows => NumberRows(base.Rows).ToArray();
    }
}
