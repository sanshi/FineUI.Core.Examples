using FineUI.Core.Examples.Pages.GridClipboard;
using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;

namespace FineUI.Core.Examples.Pages.Basic
{
    public partial class ThemePreviewModel : PageBase
    {
        // 预览只列出提供了样式的内置主题。无参数或旧链接指定了不可用的主题时，使用列表首项 Pure Black。
        private static readonly Theme[] Themes =
        {
            Theme.Pure_Black, Theme.Pure_Blue, Theme.Pure_Green, Theme.Pure_Orange, Theme.Pure_Purple,
            Theme.Cupertino, Theme.Start, Theme.Dark_Hive, Theme.Flick, Theme.South_Street
        };

        public string CurrentTheme => PageManager.Instance.Theme.ToString().ToLowerInvariant();

        public Dictionary<string, string> ThemeUrls => Themes
            .Select(theme => theme.ToString().ToLowerInvariant())
            .ToDictionary(name => name, name => ResourceHelper.GetWebResourceUrlResAxd($"themes.{name}.theme.css"));

        protected void Page_Init(object sender, EventArgs e)
        {
            // 预览链接只影响本页，不修改整个示例站保存的主题。
            var name = Request.Query["theme"].ToString();
            PageManager.Instance.CustomTheme = string.Empty;
            PageManager.Instance.LoadingCSSNumber = 1;
            PageManager.Instance.Theme = Themes.FirstOrDefault(
                theme => string.Equals(theme.ToString(), name, StringComparison.OrdinalIgnoreCase), Themes[0]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                foreach (var theme in Themes)
                {
                    var name = theme.ToString();
                    ddlTheme.Items.Add(new ListItem(name.Replace('_', ' '), name.ToLowerInvariant()));
                }
                ddlTheme.SelectedValue = CurrentTheme;

                var orders = CellRangeOrders.GetHeaderRows();
                foreach (var warehouse in orders.AsEnumerable().Select(row => row.Field<string>("Warehouse")).Distinct())
                {
                    ddlOrderWarehouse.Items.Add(new ListItem(warehouse, warehouse));
                }

                Grid1.DataSource = orders;
                Grid1.DataBind();

                // 只有企业版声明了选区页签。两个表格使用同一批数据，各自保留分页和选择。
                if (GridRange != null)
                {
                    GridRange.DataSource = orders;
                    GridRange.DataBind();
                }
            }
        }
    }
}
