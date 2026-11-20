using Microsoft.AspNetCore.Mvc;
using static ExcelExportExamples.ExcelExampleData;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class ExistingFileModel : ExcelExamplePageBase
    {
        public ExistingFileModel() : base()
        {
        }

        public IActionResult OnPostDownload()
        {
            var stream = System.IO.File.OpenRead(ResourcePath(HttpContext, "res/menu.xml"));
            return File(stream, "text/xml", "示例菜单.xml");
        }
    }
}
