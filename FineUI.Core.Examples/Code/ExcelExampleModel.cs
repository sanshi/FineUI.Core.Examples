using System.Collections.Generic;
using ExcelExportExamples;

namespace FineUI.Core.Examples
{
    // 展示页共享查询参数和表格数据，同时沿用示例站的主题与语言设置。
    public abstract class ExcelExampleModel : PageBase
    {
        protected ExcelExampleModel(string scenario, params string[] columnIds)
        {
            Scenario = scenario;
            ColumnIds = string.Join(",", columnIds);
        }

        public string Scenario { get; }
        public string ColumnIds { get; }
        public virtual string Customer => "C001";
        public virtual string Sort => "id";
        public virtual string Variant => string.Empty;
        public virtual int PageIndex => 0;

        public IReadOnlyList<DemoOrder> Rows =>
            ExcelExportDemo.VisibleRows(Scenario, Customer, Sort, PageIndex, Variant);

        public string ColumnTitle(string id) => ExcelExportDemo.Title(id, Variant);

        protected int ReadPageIndex()
        {
            return int.TryParse(Request.Query["pageIndex"], out int index) && index is >= 0 and <= 2 ? index : 0;
        }
    }
}
