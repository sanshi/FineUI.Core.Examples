using System.Collections.Generic;
using System.Linq;
using ExcelExportExamples;

namespace FineUI.Core.Examples
{
    // 保留示例站的主题与语言，展示和下载由对应页面共用取数方法。
    public abstract class ExcelExamplePageBase : PageBase
    {
        public virtual IReadOnlyList<DemoOrder> Rows => ExcelExampleData.OrderRows().ToArray();

        public virtual string ColumnTitle(string id) => ExcelExampleData.Title(id);
    }
}
