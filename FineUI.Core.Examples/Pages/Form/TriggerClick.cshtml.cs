using System;
using Microsoft.AspNetCore.Mvc;

namespace FineUI.Core.Examples.Pages.Form
{
    public partial class TriggerClickModel : PageBase
    {
        protected void tbxBill_Verify_Click(object sender, TriggerClickEventArgs e)
        {
            Alert.Show((tbxBill.Text ?? String.Empty).Trim() == "BX101" ? "校验通过" : "无权查看");
        }

        protected void tbxBill_Details_Click(object sender, TriggerClickEventArgs e)
        {
            Alert.Show((tbxBill.Text ?? String.Empty).Trim() == "BX101" ? "交通费 80 元" : "无权查看");
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            Alert.Show("当前单号 " + System.Net.WebUtility.HtmlEncode(tbxBill.Text));
        }
    }
}
