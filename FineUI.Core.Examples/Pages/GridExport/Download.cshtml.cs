using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExcelExportExamples
{
    // 文件请求使用独立处理器，不加载或重建展示表格。
    public sealed class ExcelDownloadModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public ExcelDownloadModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public IActionResult OnGet()
        {
            Response.Headers.Allow = "POST";
            return StatusCode(405);
        }

        public Task<IActionResult> OnPostAsync([FromForm] DemoRequest request)
        {
            if (!ModelState.IsValid)
            {
                return Task.FromResult<IActionResult>(BadRequest(new ValidationProblemDetails(ModelState)));
            }

            return ExcelExportDemo.DownloadAsync(request, _environment.WebRootPath, HttpContext.RequestAborted);
        }
    }
}
