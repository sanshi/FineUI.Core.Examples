using System;
using System.Linq;

namespace FineUI.Core.Examples.Pages.GridFind
{
    public partial class PageItemsModel : PageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            // 表格中没有常驻查找框，预先加载打开浮动查找条所需的脚本。
            PageManager.Instance.RequireModules(ClientModule.GridFind);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPage();
            }
        }

        private void BindPage()
        {
            var students = FindStudents.Query(hfYear.Text);
            Grid1.RecordCount = students.Count();
            Grid1.DataSource = students.Skip(Grid1.PageIndex * Grid1.PageSize).Take(Grid1.PageSize).ToList();
            Grid1.DataBind();
        }

        protected void Grid1_PageIndexChanged(object sender, GridPageEventArgs e)
        {
            BindPage();
        }

        protected void tbxYear_Search(object sender, EventArgs e)
        {
            // 回车、放大镜、失焦或清空图标都使用当前年份重新查询。
            hfYear.Text = tbxYear.Text.Trim();
            Grid1.PageIndex = 0;
            BindPage();
        }
    }
}
