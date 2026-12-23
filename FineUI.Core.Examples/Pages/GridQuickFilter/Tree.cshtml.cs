using System;

namespace FineUI.Core.Examples.Pages.GridQuickFilter
{
    public partial class TreeModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = DataSourceUtil.GetTreeDataTable();
                Grid1.DataBind();
            }
        }
    }
}
