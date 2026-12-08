using System;
using FineUI.Core.Examples.Code;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.Pages.DropDownList
{
    public partial class DataUrlLoadingStatusModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSlow_Click(object sender, EventArgs e)
        {
            ddlCustomer.ClearSelection();
            ddlCustomer.DataUrl = Url.Content("~/DropDownList/DataUrlData?scenario=slow");
        }

        protected void btnEmpty_Click(object sender, EventArgs e)
        {
            ddlCustomer.ClearSelection();
            ddlCustomer.DataUrl = Url.Content("~/DropDownList/DataUrlData?scenario=empty");
        }

        protected void btnFailure_Click(object sender, EventArgs e)
        {
            ddlCustomer.ClearSelection();
            ddlCustomer.DataUrl = Url.Content("~/DropDownList/DataUrlData?scenario=retry&caseId=") + Guid.NewGuid().ToString("N");
        }

        protected void btnInvalidSelection_Click(object sender, EventArgs e)
        {
            ddlCustomer.ClearSelection();
            ddlCustomer.DataUrl = Url.Content("~/DropDownList/DataUrlData");
            ddlCustomer.SelectedValue = "C99999";
        }
    }
}
