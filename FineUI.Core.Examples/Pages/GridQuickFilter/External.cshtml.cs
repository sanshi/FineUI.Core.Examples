using System;

namespace FineUI.Core.Examples.Pages.GridQuickFilter
{
    public partial class ExternalModel : PageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            PageManager.Instance.RequireModules(ClientModule.GridQuickFilter);
        }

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
