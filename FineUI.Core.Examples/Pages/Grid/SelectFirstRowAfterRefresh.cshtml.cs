using System;
using System.Linq;

namespace FineUI.Core.Examples.Pages.Grid
{
    public partial class SelectFirstRowAfterRefreshModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = GetRows(sortByScore: false);
                Grid1.DataBind();
            }
        }

        private static object[] GetRows(bool sortByScore)
        {
            var rows = new[]
            {
                new { Name = "张三", Score = 90 },
                new { Name = "李四", Score = 75 },
                new { Name = "王五", Score = 86 }
            };
            return sortByScore ? rows.OrderBy(row => row.Score).ToArray() : rows;
        }

        private void RefreshGrid(object[] rows)
        {
            Grid1.DataSource = rows;
            Grid1.DataBind();

            // 浏览器加载新结果后才选中第一行，查询结果为空时没有选中行。
            Grid1.SelectRowAt(0);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid(GetRows(sortByScore: true));
        }

        protected void btnSelectRows_Click(object sender, EventArgs e)
        {
            Grid1.SelectRowsAt(0, 2);
        }

        protected void btnLoadEmpty_Click(object sender, EventArgs e)
        {
            RefreshGrid(Array.Empty<object>());
        }
    }
}
