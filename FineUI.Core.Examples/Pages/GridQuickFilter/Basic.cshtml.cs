using System;

namespace FineUI.Core.Examples.Pages.GridQuickFilter
{
    public partial class BasicModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = Student.GetStudents();
                Grid1.DataBind();
            }
        }
    }
}
