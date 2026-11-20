using System.Threading.Tasks;
using ExcelExportExamples;
using FineUI.Core.Exporting;
using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class ImagesModel : ExcelExamplePageBase
    {
        public ImagesModel() : base("OrderNo", "Picture")
        {
        }

        public async Task<IActionResult> OnPostDownloadAsync([FromForm] DemoRequest request)
        {
            if (request.Validate(ModelState, "current") is { } error)
            {
                return error;
            }

            if (request.Engine is not ("miniexcel" or "closedxml"))
            {
                return DemoRequest.Error("请选择 MiniExcel 或 ClosedXML。");
            }
            ExcelEngine engine = request.Engine == "closedxml" ? ExcelEngine.ClosedXml : ExcelEngine.MiniExcel;

            byte[] picture = System.IO.File.ReadAllBytes(ResourcePath(HttpContext, "res/images/16/1.png"));
            var profile = new ExcelProfile<DemoOrder>(new[]
            {
                OrderNoColumn(),
                ExcelColumn<DemoOrder>.Picture("Picture", "分组图片", row => picture)
            });
            if (!profile.TryResolve(request.ColumnIds, out var plan, out var message))
            {
                return DemoRequest.Error(message);
            }

            var rows = PageRows(ReadOrders(request.Customer, request.Sort, request.Variant), request.PageIndex);

            var options = new ExcelExportOptions
            {
                Engine = engine,
                FileName = engine == ExcelEngine.ClosedXml ? "订单-ClosedXML.xlsx" : "订单-MiniExcel.xlsx"
            };
            return await ExcelExporter.ExportAsync(rows, plan, options, HttpContext.RequestAborted);
        }
    }
}
