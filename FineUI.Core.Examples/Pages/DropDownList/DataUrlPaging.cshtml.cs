using System;
using FineUI.Core.Examples.Code;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.Pages.DropDownList
{
    public partial class DataUrlPagingModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRead_Click(object sender, EventArgs e)
        {
            labResult.Text = DataUrlCustomers.ReadSelection(ddlCustomer.SelectedValueArray);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlCustomer.ClearSelection();
        }
    }
}
