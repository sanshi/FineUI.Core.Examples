using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;

namespace ExcelExportExamples
{
    internal static class StudentExcelExport
    {
        private static readonly ExcelHeaderGroup StudentGroup = new("StudentGroup", "分组一");
        private static readonly ExcelHeaderGroup Scores = new("Scores", "考试成绩");

        public static async Task<IActionResult> DownloadAsync(DemoRequest request, DataTable students,
            string webRoot, CancellationToken token)
        {
            if (request.Scope != "all")
            {
                return new BadRequestObjectResult(new ProblemDetails { Title = "请选择下载完整的学生表格。" });
            }

            bool grouped = request.Scenario == "StudentGroupHeaders";
            var images = new StudentGroupImages(webRoot);
            var profile = new ExcelProfile<StudentRow>(Columns(grouped, images));
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return new BadRequestObjectResult(new ProblemDetails { Title = message });
            }

            var rows = students.AsEnumerable().Select((row, index) => new StudentRow(index + 1, row));
            return await ExcelExporter.ExportAsync(rows, plan, new ExcelExportOptions
            {
                Engine = ExcelEngine.ClosedXml,
                FileName = grouped ? "学生成绩.xlsx" : "学生分组.xlsx"
            }, token);
        }

        private static IEnumerable<ExcelColumn<StudentRow>> Columns(bool grouped, StudentGroupImages images)
        {
            yield return ExcelColumn<StudentRow>.Number("Number", "序号", row => row.Number);

            if (grouped)
            {
                // “分组一”覆盖姓名到总成绩，“考试成绩”只覆盖其中三列成绩。
                yield return ExcelColumn<StudentRow>.Text("Name", "姓名", row => row.Data.Field<string>("Name"), StudentGroup);
                yield return ExcelColumn<StudentRow>.Text("Gender", "性别", Gender, StudentGroup);
                yield return ExcelColumn<StudentRow>.Number("ChineseScore", "语文成绩", row => row.Data.Field<int>("ChineseScore"),
                    null, StudentGroup, Scores);
                yield return ExcelColumn<StudentRow>.Number("MathScore", "数学成绩", row => row.Data.Field<int>("MathScore"),
                    null, StudentGroup, Scores);
                yield return ExcelColumn<StudentRow>.Number("TotalScore", "总成绩", row => row.Data.Field<int>("TotalScore"),
                    null, StudentGroup, Scores);
                yield return ExcelColumn<StudentRow>.Text("Major", "所学专业", row => row.Data.Field<string>("Major"));
            }
            else
            {
                yield return ExcelColumn<StudentRow>.Text("Name", "姓名", row => row.Data.Field<string>("Name"));
                yield return ExcelColumn<StudentRow>.Text("Gender", "性别", Gender);
                yield return ExcelColumn<StudentRow>.Number("EntranceYear", "入学年份", row => row.Data.Field<int>("EntranceYear"));
                yield return ExcelColumn<StudentRow>.Boolean("AtSchool", "是否在校", row => row.Data.Field<bool>("AtSchool"));
                yield return ExcelColumn<StudentRow>.Text("Major", "所学专业", row => row.Data.Field<string>("Major"));
                yield return ExcelColumn<StudentRow>.Picture("Group", "分组", row => images.Read(row.Data.Field<int>("Group")));
            }

            yield return ExcelColumn<StudentRow>.Date("LogTime", "注册日期", row => row.Data.Field<DateTime>("LogTime"));
        }

        private static string Gender(StudentRow row) => row.Data.Field<int>("Gender") == 1 ? "男" : "女";

        private sealed record StudentRow(int Number, DataRow Data);
    }
}
