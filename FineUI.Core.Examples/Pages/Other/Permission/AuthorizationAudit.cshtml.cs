using Microsoft.AspNetCore.Http;
using System;

namespace FineUI.Core.Examples.Pages.Other.Permission
{
    public partial class AuthorizationAuditModel : PageBase
    {
        [AuditPower("Delete")]
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            labResult.Text = "单条删除事件已执行";
        }

        [AuditPower("Delete")]
        protected void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            labResult.Text = "批量删除事件已执行";
        }

        protected void btnRead_Click(object sender, EventArgs e)
        {
            labResult.Text = HttpContext.Session.GetString(AuditPowerAttribute.LastDenialKey) ?? "当前会话还没有记录";
        }
    }
}
