using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class EmptyValuesModel : ExcelExamplePageBase
    {
        public EmptyValuesModel() : base("Amount", "CreatedAt")
        {
        }

        public override string Variant => Request.Query["variant"] == "empty" ? "empty" : string.Empty;

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "current") is { } error)
            {
                return error;
            }

            var profile = new ExcelProfile<DemoOrder>(new[]
            {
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
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }

        protected override IEnumerable<DemoOrder> ReadOrders(string customer, string sort, string variant) =>
            variant == "empty" ? Array.Empty<DemoOrder>() : OrderRows(customer, sort, includeNulls: true);
    }
}
