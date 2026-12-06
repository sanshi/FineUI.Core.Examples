using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace ExcelExportExamples
{
    // 表格和工作簿共用显示名称，例如修改 OrderNo 的标注时，两处表头都会采用新标题。
    public sealed class DemoOrder
    {
        internal const int PictureGroup = 1;

        public int Id { get; set; }

        [Display(Name = "订单编号")]
        public string OrderNo { get; set; } = string.Empty;

        [Display(Name = "客户名称")]
        public string CustomerName { get; set; } = string.Empty;

        [Display(Name = "联系电话")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "订单金额")]
        public decimal Amount { get; set; }

        [Display(Name = "下单日期")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "状态")]
        public string Status { get; set; } = string.Empty;

        [Display(Name = "已审核")]
        public bool Approved { get; set; }

        [Display(Name = "审核标记")]
        public string ApprovalText => Approved ? "√" : "×";

        [Display(Name = "语文")]
        public int Chinese => 91;

        [Display(Name = "数学")]
        public int Math => 89;

        [Display(Name = "总分")]
        public int Total => Chinese + Math;

        [Display(Name = "分组图片")]
        public int Picture => PictureGroup;
    }

    public static class ExcelExampleData
    {
        public const int PageSize = 20;

        public static IActionResult BadDownloadRequest(string title) => new BadRequestObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status400BadRequest,
            Title = title
        });

        // 固定导出列由后台按声明顺序解析。例如按编号、金额、日期声明三列，生成的文件也按这个顺序写列。
        internal static ExcelExportColumns<T> ResolveFixedColumns<T>(params ExcelColumn<T>[] columns)
        {
            var profile = new ExcelProfile<T>(columns);
            if (!profile.TryResolveColumns(columns.Select(column => column.Id), out var exportColumns, out var message))
            {
                throw new InvalidOperationException(message);
            }

            return exportColumns;
        }

        public static int FullOrderCount(string customer) => customer == "C002" ? 12 : 45;

        public static int ReadPageIndex(HttpRequest request) =>
            int.TryParse(request.Query["pageIndex"], out int index) && index is >= 0 and <= 2 ? index : 0;

        public static string ResourcePath(HttpContext context, string relativePath)
        {
            var environment = context.RequestServices.GetRequiredService<IWebHostEnvironment>();
            return System.IO.Path.Combine(environment.WebRootPath, relativePath);
        }

        public static IEnumerable<DemoOrder> OrderRows(string customer = "C001", int count = 5, int tiedAmounts = 2)
        {
            int offset = customer == "C002" ? 100 : 0;
            string name = offset == 0 ? "晨光商贸" : "星河科技";

            // 展示和导出共用脱敏投影，例如 13812345678 在此处变为 138****5678。
            return Enumerable.Range(1, count).Select(index => new DemoOrder
            {
                Id = offset + index,
                OrderNo = index == 2 && offset == 0 ? "12345678901234567890" : (1024 + offset + index).ToString("D6"),
                CustomerName = name,
                Phone = MaskPhone("13812345678"),
                Amount = index <= tiedAmounts ? 1280.50m : index * 100m,
                CreatedAt = new DateTime(2026, 11, 13).AddDays(index),
                Status = index % 2 == 1 ? "待审批" : "已完成",
                Approved = index % 2 == 0
            });
        }

        public static IEnumerable<DemoOrder> PageRows(IEnumerable<DemoOrder> rows, int pageIndex) =>
            rows.Skip(pageIndex * PageSize).Take(PageSize);

        private static string MaskPhone(string phone) => phone[..3] + "****" + phone[^4..];

        public static ExcelColumn<DemoOrder> OrderNoColumn()
        {
            const string propertyName = nameof(DemoOrder.OrderNo);
            return ExcelColumn<DemoOrder>.Text("OrderNo", GetDisplayName(propertyName), row => row.OrderNo);
        }

        public static ExcelColumn<DemoOrder> CustomerColumn()
        {
            const string propertyName = nameof(DemoOrder.CustomerName);
            return ExcelColumn<DemoOrder>.Text("CustomerName", GetDisplayName(propertyName), row => row.CustomerName);
        }

        public static ExcelColumn<DemoOrder> PhoneColumn()
        {
            const string propertyName = nameof(DemoOrder.Phone);
            return ExcelColumn<DemoOrder>.Text("Phone", GetDisplayName(propertyName), row => row.Phone);
        }

        public static ExcelColumn<DemoOrder> AmountColumn()
        {
            const string propertyName = nameof(DemoOrder.Amount);
            return ExcelColumn<DemoOrder>.Number("Amount", GetDisplayName(propertyName), row => row.Amount, "#,##0.00");
        }

        public static ExcelColumn<DemoOrder> DateColumn()
        {
            const string propertyName = nameof(DemoOrder.CreatedAt);
            return ExcelColumn<DemoOrder>.Date("CreatedAt", GetDisplayName(propertyName), row => row.CreatedAt);
        }

        // 参数是模型属性名，例如 CustomerName。导出列 ID 由各列定义单独指定，供页面选择列时使用。
        internal static string GetDisplayName(string propertyName)
        {
            var property = typeof(DemoOrder).GetProperty(propertyName)
                ?? throw new ArgumentException("找不到订单属性 " + propertyName, nameof(propertyName));
            return property.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? property.Name;
        }
    }
}
