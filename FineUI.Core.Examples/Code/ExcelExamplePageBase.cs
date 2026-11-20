using System.Collections.Generic;
using System.Linq;
using ExcelExportExamples;

namespace FineUI.Core.Examples
{
    // 保留示例站的主题与语言，展示和下载由对应页面共用取数方法。
    public abstract class ExcelExamplePageBase : PageBase
    {
        protected ExcelExamplePageBase(params string[] columnIds)
        {
            ColumnIds = string.Join(",", columnIds);
        }

        public string ColumnIds { get; }
        public virtual string Customer => "C001";
        public virtual string Sort => "id";
        public virtual string Variant => string.Empty;
        public virtual int PageIndex => 0;

        public virtual IReadOnlyList<DemoOrder> Rows =>
            ExcelExampleData.PageRows(ReadOrders(Customer, Sort, Variant), PageIndex).ToArray();

        protected virtual IEnumerable<DemoOrder> ReadOrders(string customer, string sort, string variant) =>
            ExcelExampleData.OrderRows(customer, sort);

        public virtual string ColumnTitle(string id) => ExcelExampleData.Title(id);

        protected int ReadPageIndex() => ExcelExampleData.ReadPageIndex(Request);
    }
}
