using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class VisibleImageColumnsModel : ExcelExamplePageBase
    {
        public VisibleImageColumnsModel() : base("Number", "Name", "Gender", "EntranceYear", "AtSchool", "Major", "Group", "LogTime")
        {
        }

        public DataTable Students => DataSourceUtil.GetDataTable();

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "all") is { } error)
            {
                return error;
            }

            var images = new StudentGroupImages(ResourcePath(HttpContext, ""));
            var profile = new ExcelProfile<StudentRow>(new[]
            {
                ExcelColumn<StudentRow>.Number("Number", "序号", row => row.Number),
                ExcelColumn<StudentRow>.Text("Name", "姓名", row => row.Data.Field<string>("Name")),
                ExcelColumn<StudentRow>.Text("Gender", "性别", Gender),
                ExcelColumn<StudentRow>.Number("EntranceYear", "入学年份", row => row.Data.Field<int>("EntranceYear")),
                ExcelColumn<StudentRow>.Boolean("AtSchool", "是否在校", row => row.Data.Field<bool>("AtSchool")),
                ExcelColumn<StudentRow>.Text("Major", "所学专业", row => row.Data.Field<string>("Major")),
                ExcelColumn<StudentRow>.Picture("Group", "分组", row => images.Read(row.Data.Field<int>("Group"))),
                ExcelColumn<StudentRow>.Date("LogTime", "注册日期", row => row.Data.Field<DateTime>("LogTime"))
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            using var table = DataSourceUtil.GetDataTable();
            var rows = table.AsEnumerable().Select((row, index) => new StudentRow(index + 1, row));

            var options = new ExcelExportOptions
            {
                Engine = ExcelEngine.ClosedXml,
                FileName = "学生分组.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }

        private static string Gender(StudentRow row) => row.Data.Field<int>("Gender") == 1 ? "男" : "女";

        private sealed record StudentRow(int Number, DataRow Data);
    }
}
