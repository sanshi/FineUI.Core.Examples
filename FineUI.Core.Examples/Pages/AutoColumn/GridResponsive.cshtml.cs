using System;

namespace FineUI.Core.Examples.Pages.AutoColumn
{
    public partial class GridResponsiveModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = DataSourceUtil.GetDataTable();
                Grid1.DataBind();
                Grid2.DataSource = DataSourceUtil.GetDataTable();
                Grid2.DataBind();
            }
        }




    }
}
