using System;

namespace FineUI.Core.Examples.Pages.GridQuickFilter
{
    public partial class TextModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = Student.GetStudents();
                Grid1.DataBind();
            }
        }

        protected void btnRead_Click(object sender, EventArgs e)
        {
            string keyword = Grid1.QuickFilterText;
            labResult.Text = "当前关键词：" + (string.IsNullOrEmpty(keyword) ? "（空）" : keyword);
        }

        protected void btnSet_Click(object sender, EventArgs e)
        {
            Grid1.QuickFilterText = "物理";
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Grid1.QuickFilterText = string.Empty;
        }
    }
}
