using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExcelExportExamples
{
    public sealed record DemoOrder(int Id, string OrderNo, string CustomerName, string Phone,
        decimal? Amount, DateTime? CreatedAt, string Status, bool Approved, int Quantity,
        string Note, string Department, decimal InternalCost, int Sequence = 0);

    public sealed class DemoRequest
    {
        public string Scenario { get; set; }
        public string Engine { get; set; }
        public string Scope { get; set; }
        public string Customer { get; set; }
        public string Sort { get; set; }
        public int PageIndex { get; set; }
        public int RowId { get; set; }
        public string Variant { get; set; }
        public string[] ColumnIds { get; set; }
        public Dictionary<int, decimal> Inputs { get; set; } = new();
    }

    public static class ExcelExportDemo
    {
        private const int PageSize = 20;

        public static string Title(string id, string variant) => id switch
        {
            "OrderNo" => "订单编号",
            "CustomerName" => "客户名称",
            "Phone" => "联系电话",
            "Amount" => variant == "tax" ? "含税金额" : "订单金额",
            "CreatedAt" => "下单日期",
            "Quantity" => "数量",
            "Sequence" => "序号",
            "Status" => "状态",
            "Approved" => "已审核",
            "ApprovalText" => "审核标记",
            "Picture" => "分组图片",
            "Note" => "公式样式文字",
            "Department" => "特殊文字",
            _ => throw new ArgumentException("未登记的列。", nameof(id))
        };

        public static IReadOnlyList<DemoOrder> VisibleRows(string scenario, string customer, string sort, int page, string variant)
        {
            return Query(scenario, customer, sort, variant)
                .Skip(page * PageSize)
                .Take(PageSize)
                .Select((row, index) => row with { Sequence = index + 1 + (variant == "query" ? page * PageSize : 0) })
                .ToArray();
        }

        private static IEnumerable<DemoOrder> Query(string scenario, string customer, string sort, string variant)
        {
            if (scenario == "EmptyValues" && variant == "empty")
            {
                return Array.Empty<DemoOrder>();
            }

            int count = scenario is "CurrentPageAndAll" or "ColumnOrder" or "ColumnVisibility" or
                "SelectColumns" or "QueryAndSort" or "Privacy" or "RowNumbers"
                ? customer == "C002" ? 12 : 45
                : 5;
            int offset = customer == "C002" ? 100 : 0;
            string customerName = offset == 0 ? "晨光商贸" : "星河科技";

            // 展示与导出共用同一份服务器投影，完整号码无须进入浏览器。
            // 查询页的两条待审批订单金额相同，分页时可用订单 ID 验证并列记录的次序。
            int tiedOrderCount = scenario == "QueryAndSort" ? 3 : 2;
            var rows = Enumerable.Range(1, count).Select(index => new DemoOrder(
                offset + index,
                index == 2 && offset == 0 ? "12345678901234567890" : (1024 + offset + index).ToString("D6"),
                customerName,
                MaskPhone("13812345678"),
                scenario == "EmptyValues" && index == 1 ? null : index <= tiedOrderCount ? 1280.50m : index * 100m,
                scenario == "EmptyValues" && index == 2 ? null : new DateTime(2026, 11, 13).AddDays(index),
                index % 2 == 1 ? "待审批" : "已完成",
                index % 2 == 0,
                2,
                index == 1 ? "=1+1" : "'原样文本",
                index == 1 ? "A&B<部门>" : "_x0041_",
                99001m));

            if (scenario == "QueryAndSort")
            {
                rows = rows.Where(row => row.Status == "待审批");
            }
            return sort == "amount" ? rows.OrderByDescending(row => row.Amount).ThenBy(row => row.Id) : rows.OrderBy(row => row.Id);
        }

        private static string MaskPhone(string phone) => phone[..3] + "****" + phone[^4..];

        private static readonly ExcelHeaderGroup Scores = new("Scores", "成绩");
        private static readonly ExcelHeaderGroup Details = new("Details", "单科");

        private static ExcelColumn<DemoOrder>[] Rules(string scenario, string variant, byte[] picture)
        {
            var order = ExcelColumn<DemoOrder>.Text("OrderNo", Title("OrderNo", variant), row => row.OrderNo);
            var customer = ExcelColumn<DemoOrder>.Text("CustomerName", Title("CustomerName", variant), row => row.CustomerName);
            var phone = ExcelColumn<DemoOrder>.Text("Phone", Title("Phone", variant), row => row.Phone);
            var amount = ExcelColumn<DemoOrder>.Number("Amount", Title("Amount", variant), row => row.Amount, "#,##0.00");
            var date = ExcelColumn<DemoOrder>.Date("CreatedAt", Title("CreatedAt", variant), row => row.CreatedAt);
            var quantity = ExcelColumn<DemoOrder>.Number("Quantity", Title("Quantity", variant), row => row.Quantity);

            return scenario switch
            {
                "QueryAndSort" => new[]
                {
                    order, customer, amount,
                    ExcelColumn<DemoOrder>.Text("Status", "状态", row => row.Status)
                },
                "TextIdentifiers" => new[] { order },
                "NumbersAndDates" or "EmptyValues" => new[] { amount, date },
                "ValueConversion" => new[]
                {
                    ExcelColumn<DemoOrder>.Text("Status", "状态", row => row.Status),
                    ExcelColumn<DemoOrder>.Boolean("Approved", "已审核", row => row.Approved),
                    ExcelColumn<DemoOrder>.Text("ApprovalText", "审核标记", row => row.Approved ? "√" : "×")
                },
                "Privacy" or "ColumnVisibility" => new[] { order, phone, amount },
                "NativeInputs" => new[] { order, quantity },
                "EditedRows" => new[] { order, amount },
                "GroupHeaders" => new[]
                {
                    order,
                    ExcelColumn<DemoOrder>.Number("Chinese", "语文", row => 91, null, Scores, Details),
                    ExcelColumn<DemoOrder>.Number("Math", "数学", row => 89, null, Scores, Details),
                    ExcelColumn<DemoOrder>.Number("Total", "总分", row => 180, null, Scores)
                },
                "Images" => new[]
                {
                    order,
                    ExcelColumn<DemoOrder>.Picture("Picture", "分组图片", row => picture)
                },
                "SafeText" => new[]
                {
                    ExcelColumn<DemoOrder>.Text("Note", "公式样式文字", row => row.Note),
                    ExcelColumn<DemoOrder>.Text("Department", "特殊文字", row => row.Department)
                },
                "RowNumbers" => new[]
                {
                    ExcelColumn<DemoOrder>.Number("Sequence", "序号", row => row.Sequence),
                    order
                },
                _ => new[] { order, customer, amount, date }
            };
        }

        public static async Task<IActionResult> DownloadAsync(DemoRequest request, string webRoot, CancellationToken token)
        {
            if (request.Customer is not ("C001" or "C002") || request.Sort is not ("id" or "amount")
                || request.Scope is not ("current" or "all" or "row") || request.PageIndex is < 0 or > 2
                || !Scenarios.Contains(request.Scenario))
            {
                return Error("导出参数无效。");
            }

            if (request.Scenario is "StudentGroupHeaders" or "StudentImages")
            {
                using var students = FineUI.Core.Examples.DataSourceUtil.GetDataTable();
                return await StudentExcelExport.DownloadAsync(request, students, webRoot, token);
            }

            if (request.Scenario == "ExistingFile")
            {
                var stream = File.OpenRead(Path.Combine(webRoot, "res", "menu.xml"));
                return new FileStreamResult(stream, "text/xml") { FileDownloadName = "示例菜单.xml" };
            }

            if (request.Scenario is "EngineComparison" or "Images" &&
                request.Engine is not ("miniexcel" or "closedxml"))
            {
                return Error("请选择 MiniExcel 或 ClosedXML。");
            }

            ExcelEngine engine = request.Scenario switch
            {
                "BasicClosedXml" or "GroupHeaders" => ExcelEngine.ClosedXml,
                "EngineComparison" or "Images" when request.Engine == "closedxml" => ExcelEngine.ClosedXml,
                _ => ExcelEngine.MiniExcel
            };
            bool draft = request.Scenario is "NativeInputs" or "EditedRows";
            bool singleRow = request.Scenario is "RowCommand" or "RowDoubleClick";
            if ((draft && request.Scope != "current") || (singleRow != (request.Scope == "row")))
            {
                return Error("本页不支持该导出范围。");
            }

            var defaults = new ExcelExportOptions();
            var options = new ExcelExportOptions
            {
                Engine = engine,
                FileName = engine == ExcelEngine.ClosedXml ? "订单-ClosedXML.xlsx" : "订单-MiniExcel.xlsx",
                MaxRows = request.Scenario == "ExportLimits" && request.Variant == "rows" ? 2 : defaults.MaxRows,
                MaxFileBytes = request.Scenario == "ExportLimits" && request.Variant == "bytes" ? 200 : defaults.MaxFileBytes
            };

            if (request.Scenario == "DataTable")
            {
                return await ExportTableAsync(request, options, token);
            }

            IEnumerable<DemoOrder> rows = Query(request.Scenario, request.Customer, request.Sort, request.Variant);
            if (singleRow)
            {
                // 下载请求只带行 ID。示例的查询已把可访问记录限制在所选客户中。
                DemoOrder order = rows.SingleOrDefault(row => row.Id == request.RowId);
                if (order == null)
                {
                    return new NotFoundResult();
                }

                rows = new[] { order };
            }
            else if (request.Scope == "current")
            {
                rows = rows.Skip(request.PageIndex * PageSize).Take(PageSize);
            }

            if (draft)
            {
                DemoOrder[] editable = rows.ToArray();
                var editableIds = editable.Select(row => row.Id).ToHashSet();
                if (request.Inputs.Any(input => !editableIds.Contains(input.Key) || input.Value is < 0 or > 1000000
                    || (request.Scenario == "NativeInputs" && decimal.Truncate(input.Value) != input.Value)))
                {
                    return Error("存在不属于本页或超出范围的编辑值。");
                }

                // 只覆盖本专题的允许字段，例如数量 2 改为 9。不会写回数据源。
                rows = editable.Select(row => request.Inputs.TryGetValue(row.Id, out decimal value)
                    ? request.Scenario == "NativeInputs" ? row with { Quantity = (int)value } : row with { Amount = value }
                    : row);
            }

            int sequenceStart = request.Scope == "current" && request.Variant == "query" ? request.PageIndex * PageSize : 0;
            rows = rows.Select((row, index) => row with { Sequence = sequenceStart + index + 1 });

            byte[] picture = request.Scenario == "Images"
                ? File.ReadAllBytes(Path.Combine(webRoot, "res", "images", "16", "1.png"))
                : null;
            var profile = new ExcelProfile<DemoOrder>(Rules(request.Scenario, request.Variant, picture));
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return Error(message);
            }

            if (request.Scenario == "Cancellation")
            {
                rows = ReadSlowly(rows, token);
            }

            return await ExcelExporter.ExportAsync(rows, plan, options, token);
        }

        private static IEnumerable<DemoOrder> ReadSlowly(IEnumerable<DemoOrder> rows, CancellationToken token)
        {
            foreach (DemoOrder row in rows)
            {
                // 让访问者有时间取消当前请求，且取消后不会继续读取下一行。
                if (token.WaitHandle.WaitOne(TimeSpan.FromMilliseconds(700)))
                {
                    token.ThrowIfCancellationRequested();
                }

                yield return row;
            }
        }

        public static DataTable CreateTable(bool empty)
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

        private static async Task<IActionResult> ExportTableAsync(DemoRequest request, ExcelExportOptions options, CancellationToken token)
        {
            using var table = CreateTable(request.Variant == "empty");
            var profile = new ExcelProfile<DataRow>(new[]
            {
                ExcelColumn<DataRow>.Text("Name", "姓名", row => row.Field<string>("Name")),
                ExcelColumn<DataRow>.Number("Amount", "订单金额", row => row.Field<decimal?>("Amount")),
                ExcelColumn<DataRow>.Date("CreatedAt", "下单日期", row => row.Field<DateTime?>("CreatedAt"))
            });

            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return Error(message);
            }

            return await ExcelExporter.ExportAsync(table.Rows.Cast<DataRow>(), plan, options, token);
        }

        private static ObjectResult Error(string title) => new(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = title
        })
        {
            StatusCode = StatusCodes.Status400BadRequest
        };

        private static readonly HashSet<string> Scenarios = new(StringComparer.Ordinal)
        {
            "StudentGroupHeaders", "StudentImages",
            "BasicMiniExcel", "BasicClosedXml", "EngineComparison", "TextIdentifiers", "NumbersAndDates",
            "ValueConversion", "CurrentPageAndAll", "QueryAndSort", "ColumnOrder", "ColumnVisibility",
            "SelectColumns", "ColumnTitles", "Privacy", "ColumnPermissions", "NativeInputs", "EditedRows",
            "RowCommand", "RowDoubleClick", "GroupHeaders", "Images", "EmptyValues", "ExistingFile",
            "ExportLimits", "SafeText", "Cancellation", "RowNumbers", "DataTable"
        };
    }
}
