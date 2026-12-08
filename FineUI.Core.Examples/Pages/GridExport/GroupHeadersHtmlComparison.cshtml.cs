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
    public partial class GroupHeadersHtmlComparisonModel : ExcelExamplePageBase
    {
        public GroupHeadersHtmlComparisonModel() : base("Number", "Name", "Gender", "ChineseScore", "MathScore", "TotalScore", "Major", "LogTime")
        {
        }

        public DataTable Students => DataSourceUtil.GetDataTable();

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "all") is { } error)
            {
                return error;
            }

            // “分组一”覆盖姓名到总成绩，“考试成绩”只覆盖三门成绩列。
            var studentGroup = new ExcelHeaderGroup("StudentGroup", "分组一");
            var scores = new ExcelHeaderGroup("Scores", "考试成绩");
            var profile = new ExcelProfile<StudentRow>(new[]
            {
                ExcelColumn<StudentRow>.Number("Number", "序号", row => row.Number),
                ExcelColumn<StudentRow>.Text("Name", "姓名", row => row.Data.Field<string>("Name"), studentGroup),
                ExcelColumn<StudentRow>.Text("Gender", "性别", Gender, studentGroup),
                ExcelColumn<StudentRow>.Number("ChineseScore", "语文成绩", row => row.Data.Field<int>("ChineseScore"),
                    null, studentGroup, scores),
                ExcelColumn<StudentRow>.Number("MathScore", "数学成绩", row => row.Data.Field<int>("MathScore"),
                    null, studentGroup, scores),
                ExcelColumn<StudentRow>.Number("TotalScore", "总成绩", row => row.Data.Field<int>("TotalScore"),
                    null, studentGroup, scores),
                ExcelColumn<StudentRow>.Text("Major", "所学专业", row => row.Data.Field<string>("Major")),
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
                FileName = "学生成绩.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }

        private static string Gender(StudentRow row) => row.Data.Field<int>("Gender") == 1 ? "男" : "女";

        private sealed record StudentRow(int Number, DataRow Data);
    }
}
