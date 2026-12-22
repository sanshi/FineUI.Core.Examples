using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;
using Newtonsoft.Json.Linq;


namespace FineUI.Core.Examples.Pages.DropDownBox
{
    public partial class CheckBoxListEnableEditDefaultModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DropDownBox1.ReplaceSelectionWithUserInput("初始自定义值");
            }
        }


        
        protected void btnGetSelection_Click(object sender, EventArgs e)
        {
            // 自由输入和清空选择都可能没有选中值。先判断是否有自填文字，再读取已有选项。
            string text = HtmlEncode(DropDownBox1.Text);
            string[] values = DropDownBox1.Values;
            if (DropDownBox1.IsUserInput)
            {
                labResult.Text = "用户输入值：" + text;
            }
            else if (values.Length > 0)
            {
                labResult.Text = String.Format("下拉框文本：{0}（值：{1}）", text, HtmlEncode(String.Join(", ", values)));
            }
            else
            {
                labResult.Text = "下拉框为空";
            }
        }


        protected void btnSelectItem6_Click(object sender, EventArgs e)
        {
            DropDownBox1.SetSelection(
                new[] { "php", "basic" },
                new[] { "PHP", "Basic" });
        }

        protected void btnSetText_Click(object sender, EventArgs e)
        {
            DropDownBox1.ReplaceSelectionWithUserInput("用户输入值");
        }

        protected void btnSetCommaText_Click(object sender, EventArgs e)
        {
            // 逗号属于用户输入的文字，不能拆成两个选项。
            DropDownBox1.ReplaceSelectionWithUserInput("研发, 华东");
        }

        protected void btnClearSelection_Click(object sender, EventArgs e)
        {
            DropDownBox1.ClearSelection();
        }


    }
}
