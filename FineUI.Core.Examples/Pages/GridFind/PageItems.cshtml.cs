using System;
using System.Linq;

namespace FineUI.Core.Examples.Pages.GridFind
{
    public partial class PageItemsModel : PageBase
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
            var students = FindStudents.Query(hfYear.Text);
            Grid1.RecordCount = students.Count();
            Grid1.DataSource = students.Skip(Grid1.PageIndex * Grid1.PageSize).Take(Grid1.PageSize).ToList();
            Grid1.DataBind();
        }

        protected void Grid1_PageIndexChanged(object sender, GridPageEventArgs e)
        {
            BindPage();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            ApplyYear(tbxYear.Text.Trim());
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            tbxYear.Text = string.Empty;
            ApplyYear(string.Empty);
        }

        private void ApplyYear(string year)
        {
            hfYear.Text = year;
            Grid1.PageIndex = 0;
            BindPage();
        }
    }
}
