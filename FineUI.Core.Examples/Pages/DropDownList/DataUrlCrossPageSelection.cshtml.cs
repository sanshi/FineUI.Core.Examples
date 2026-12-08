using System;
using FineUI.Core.Examples.Code;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.Pages.DropDownList
{
    public partial class DataUrlCrossPageSelectionModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlInitialCustomers.SelectedValueArray = new string[] { "C00105", "C00308" };
            }
        }

        protected void btnRead_Click(object sender, EventArgs e)
        {
            labResult.Text = DataUrlCustomers.ReadSelection(ddlCustomer.SelectedValueArray);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlCustomer.ClearSelection();
        }

        protected void btnReadInitial_Click(object sender, EventArgs e)
        {
            labInitialResult.Text = DataUrlCustomers.ReadSelection(ddlInitialCustomers.SelectedValueArray);
        }
    }
}
