using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class DataTableModel : ExcelExamplePageBase
    {
        public DataTableModel() : base("Name", "Amount", "CreatedAt")
        {
        }

        public System.Data.DataTable Table => CreateTable(false);

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "current") is { } error)
            {
                return error;
            }

            var profile = new ExcelProfile<DataRow>(new[]
            {
                ExcelColumn<DataRow>.Text("Name", "姓名", row => row.Field<string>("Name")),
                ExcelColumn<DataRow>.Number("Amount", "订单金额", row => row.Field<decimal?>("Amount")),
                ExcelColumn<DataRow>.Date("CreatedAt", "下单日期", row => row.Field<DateTime?>("CreatedAt"))
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            using var table = CreateTable(request.Variant == "empty");
            var rows = table.Rows.Cast<DataRow>();

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.MiniExcel,
                FileName = "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }

        internal static DataTable CreateTable(bool empty)
        {
            var table = new DataTable();
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Amount", typeof(decimal));
            table.Columns.Add("CreatedAt", typeof(DateTime));
            table.Columns.Add("InternalMemo", typeof(string));
            if (!empty)
            {
                table.Rows.Add("陈晨", 1280.50m, new DateTime(2026, 11, 14), "机密备注 99001");
            }

            return table;
        }
    }
}
