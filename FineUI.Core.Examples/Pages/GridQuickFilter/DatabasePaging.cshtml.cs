using System.Linq;
using System;

namespace FineUI.Core.Examples.Pages.GridQuickFilter
{
    public partial class DatabasePagingModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPage();
            }
        }

        private void BindPage()
        {
            // 浏览器只收到当前页的三条记录，快速过滤不改变后台总数。
            var students = Student.GetStudents();
            Grid1.RecordCount = students.Count;
            Grid1.DataSource = students.Skip(Grid1.PageIndex * Grid1.PageSize).Take(Grid1.PageSize).ToList();
            Grid1.DataBind();
        }

        protected void Grid1_PageIndexChanged(object sender, GridPageEventArgs e)
        {
            BindPage();
        }
    }
}
