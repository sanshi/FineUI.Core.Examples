using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static System.Net.Mime.MediaTypeNames;

namespace FineUI.Core.Examples.Pages.DropDownList
{
    public partial class SelectedIndexChangedEnableEditNoForceSelectionModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        
        }


        
        protected void btnGetSelection_Click(object sender, EventArgs e)
        {
            ShowResult();
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowResult();
        }

        private void ShowResult()
        {
            // 自由输入和清空选择都可能没有选中值。先判断是否有自填文字，再读取已有选项。
            string text = HtmlEncode(DropDownList1.Text);
            string value = DropDownList1.SelectedValue;
            if (DropDownList1.IsUserInput)
            {
                labResult.Text = "用户输入值：" + text;
            }
            else if (value != null)
            {
                labResult.Text = String.Format("选中项：{0}（值：{1}）", text, HtmlEncode(value));
            }
            else
            {
                labResult.Text = "无选中项";
            }
        }


        protected void btnSelectItem6_Click(object sender, EventArgs e)
        {
            DropDownList1.SelectedValue = "Value6";
        }

    }
}