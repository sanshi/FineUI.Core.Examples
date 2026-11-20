using System;
using System.Collections.Generic;
using System.Linq;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;

namespace ExcelExportExamples
{
    public sealed record DemoOrder(int Id, string OrderNo, string CustomerName, string Phone,
        decimal? Amount, DateTime? CreatedAt, string Status, bool Approved, int Quantity,
        string Note, string Department, decimal InternalCost, int Sequence = 0);

    public sealed class DemoRequest
    {
        public string Engine { get; set; }
        public string Scope { get; set; }
        public string Customer { get; set; }
        public string Sort { get; set; }
        public int PageIndex { get; set; }
        public int RowId { get; set; }
        public string Variant { get; set; }
        public string[] ColumnIds { get; set; }
        public Dictionary<int, decimal> Inputs { get; set; } = new();

        public IActionResult Validate(ModelStateDictionary modelState, params string[] scopes)
        {
            if (!modelState.IsValid)
            {
                return new BadRequestObjectResult(new ValidationProblemDetails(modelState));
            }
            if (Customer is not ("C001" or "C002") || Sort is not ("id" or "amount") || PageIndex is < 0 or > 2)
            {
                return Error("导出参数无效。");
            }
            if (!scopes.Contains(Scope, StringComparer.Ordinal))
            {
                return Error("本页不支持该导出范围。");
            }

            return null;
        }

        public static IActionResult Error(string title) => new BadRequestObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = title
        });
    }

    public static class ExcelExampleData
    {
        public const int PageSize = 20;

        public static int FullOrderCount(string customer) => customer == "C002" ? 12 : 45;

        public static int ReadPageIndex(HttpRequest request) =>
            int.TryParse(request.Query["pageIndex"], out int index) && index is >= 0 and <= 2 ? index : 0;

        public static string ResourcePath(HttpContext context, string relativePath)
        {
            var environment = context.RequestServices.GetRequiredService<IWebHostEnvironment>();
            return System.IO.Path.Combine(environment.WebRootPath, relativePath);
        }

        public static IEnumerable<DemoOrder> OrderRows(string customer, string sort,
            int count = 5, bool includeNulls = false, int tiedAmounts = 2)
        {
            int offset = customer == "C002" ? 100 : 0;
            string name = offset == 0 ? "晨光商贸" : "星河科技";

            // 展示和导出共用脱敏投影，例如 13812345678 在此处变为 138****5678。
            var rows = Enumerable.Range(1, count).Select(index => new DemoOrder(
                offset + index,
                index == 2 && offset == 0 ? "12345678901234567890" : (1024 + offset + index).ToString("D6"),
                name,
                MaskPhone("13812345678"),
                includeNulls && index == 1 ? null : index <= tiedAmounts ? 1280.50m : index * 100m,
                includeNulls && index == 2 ? null : new DateTime(2026, 11, 13).AddDays(index),
                index % 2 == 1 ? "待审批" : "已完成",
                index % 2 == 0,
                2,
                index == 1 ? "=1+1" : "'原样文本",
                index == 1 ? "A&B<部门>" : "_x0041_",
                99001m));

            return sort == "amount" ? rows.OrderByDescending(row => row.Amount).ThenBy(row => row.Id)
                : rows.OrderBy(row => row.Id);
        }

        public static IEnumerable<DemoOrder> PageRows(IEnumerable<DemoOrder> rows, int pageIndex) =>
            rows.Skip(pageIndex * PageSize).Take(PageSize);

        public static IEnumerable<DemoOrder> NumberRows(IEnumerable<DemoOrder> rows, int start = 0) =>
            rows.Select((row, index) => row with { Sequence = start + index + 1 });

        public static bool ValidEdits(IReadOnlyList<DemoOrder> rows, Dictionary<int, decimal> inputs)
        {
            var ids = rows.Select(row => row.Id).ToHashSet();
            return inputs.All(input => ids.Contains(input.Key) && input.Value is >= 0 and <= 1000000);
        }

        private static string MaskPhone(string phone) => phone[..3] + "****" + phone[^4..];

        public static ExcelColumn<DemoOrder> OrderNoColumn() =>
            ExcelColumn<DemoOrder>.Text("OrderNo", "订单编号", row => row.OrderNo);

        public static ExcelColumn<DemoOrder> CustomerColumn() =>
            ExcelColumn<DemoOrder>.Text("CustomerName", "客户名称", row => row.CustomerName);

        public static ExcelColumn<DemoOrder> PhoneColumn() =>
            ExcelColumn<DemoOrder>.Text("Phone", "联系电话", row => row.Phone);

        public static ExcelColumn<DemoOrder> AmountColumn(string title = "订单金额") =>
            ExcelColumn<DemoOrder>.Number("Amount", title, row => row.Amount, "#,##0.00");

        public static ExcelColumn<DemoOrder> DateColumn() =>
            ExcelColumn<DemoOrder>.Date("CreatedAt", "下单日期", row => row.CreatedAt);

        public static string Title(string id) => id switch
        {
            "OrderNo" => "订单编号",
            "CustomerName" => "客户名称",
            "Phone" => "联系电话",
            "Amount" => "订单金额",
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
    }
}
