using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.Pages.DropDownList
{
    public partial class NoForceSelectionEmptyModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DropDownList1.ReplaceSelectionWithUserInput("初始自定义值");
            }
        }


        protected void btnGetSelection_Click(object sender, EventArgs e)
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

        protected void btnRebindData_Click(object sender, EventArgs e)
        {
            // PersistItems 默认为 true，回发时客户端把当前列表项随 F_STATE 带回，Items.Count 即为
            // 点击时下拉列表的真实项数——按此在“绑定 9 项”与“清空”间切换（无需从客户端另取参数）
            if (DropDownList1.Items.Count == 0)
            {
                List<string> strList = new List<string>();
                strList.Add("可选项1");
                strList.Add("可选项2");
                strList.Add("可选项3");
                strList.Add("可选项4");
                strList.Add("可选项5");
                strList.Add("可选项6");
                strList.Add("可选择项7");
                strList.Add("可选择项8");
                strList.Add("可选择项9");

                DropDownList1.DataSource = strList;
                DropDownList1.DataBind();
            }
            else
            {
                // 只清空候选项，保留用户输入的文字。需要全部重置时再调用 ClearSelection()。
                DropDownList1.Items.Clear();
            }
        }


        protected void btnSetText_Click(object sender, EventArgs e)
        {
            DropDownList1.ReplaceSelectionWithUserInput("用户输入值");
        }

    }
}