using System;
using FineUI.Core.Examples.Code;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.Pages.DropDownList
{
    public partial class DataUrlSelectedValueLookupModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlCustomer.SelectedValue = "C00105";
            }
        }

        protected void btnSelectPreset_Click(object sender, EventArgs e)
        {
            ddlCustomer.SelectedValue = "C00308";
        }
    }
}
