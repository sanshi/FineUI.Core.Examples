using System;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.Pages.GridFind
{
    public partial class ToolbarModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = DataSourceUtil.GetDataTable();
                Grid1.DataBind();
            }
        }
    }
}
