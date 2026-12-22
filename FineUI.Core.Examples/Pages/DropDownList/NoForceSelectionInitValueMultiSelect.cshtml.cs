using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.Pages.DropDownList
{
    public partial class NoForceSelectionInitValueMultiSelectModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        
        }


        
        protected void btnGetSelection_Click(object sender, EventArgs e)
        {
            // 自由输入和清空选择都可能没有选中值。先判断是否有自填文字，再读取已有选项。
            string text = HtmlEncode(DropDownList1.Text);
            string[] values = DropDownList1.SelectedValueArray;
            if (DropDownList1.IsUserInput)
            {
                labResult.Text = "用户输入值：" + text;
            }
            else if (values.Length > 0)
            {
                labResult.Text = String.Format("选中项文本：{0}<br/>选中项值：{1}", text, HtmlEncode(String.Join(", ", values)));
            }
            else
            {
                labResult.Text = "无选中项";
            }
        }

        protected void btnSelectItem6_Click(object sender, EventArgs e)
        {
            DropDownList1.SelectedValueArray = new string[] { "Value4", "Value6" };
        }

        protected void btnSetText_Click(object sender, EventArgs e)
        {
            DropDownList1.ReplaceSelectionWithUserInput("用户输入值");
        }

    }
}