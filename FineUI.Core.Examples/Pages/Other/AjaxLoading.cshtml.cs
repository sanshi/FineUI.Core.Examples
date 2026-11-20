using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.Pages.Other
{
    public partial class AjaxLoadingModel : PageBase
    {
        public void Page_Init(object sender, EventArgs e)
        {
            PageManager.Instance.AjaxLoadingType = AjaxLoadingType.Mask;
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }


        
        protected void Button1_Click(object sender, EventArgs e)
        {
            System.Threading.Thread.Sleep(1000);
        }

        protected void btnEnablePostbackProtection_Click(object sender, EventArgs e)
        {
            // 让“回发时保持按钮可用”在下一次发请求时临时禁用，避免等待期间重复提交。
            Button7.DisableControlBeforePostBack = true;
        }

    }
}
