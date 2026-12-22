using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.Pages.Form
{
    public partial class TriggerBoxIconUrlModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        

        protected void btnCloseWindow_Click(object sender, EventArgs e)
        {
            Window1.Hidden = true;
            TriggerBox1.Text = "弹出窗口被关闭了";
        }


        protected void TwinTriggerBox1_Trigger2Click(object sender, EventArgs e)
        {
            // 点击 TwinTriggerBox 的搜索按钮
            if (!String.IsNullOrEmpty(TwinTriggerBox1.Text))
            {
                // 执行搜索动作
                ShowNotify(String.Format("在关键词“{0}”中搜索", TwinTriggerBox1.Text));

                TwinTriggerBox1.ShowTrigger1 = true;
            }
            else
            {
                ShowNotify("请输入你要搜索的关键词！");
            }
        }


        protected void TwinTriggerBox1_Trigger1Click(object sender, EventArgs e)
        {
            // 点击 TwinTriggerBox 的取消按钮
            ShowNotify("取消搜索！");

            // 执行清空动作
            TwinTriggerBox1.Text = "";
            TwinTriggerBox1.ShowTrigger1 = false;
        }

        protected void btnToggleIcon_Click(object sender, EventArgs e)
        {
            if (TriggerBox1.TriggerIcon == TriggerIcon.None)
            {
                TriggerBox1.TriggerIconUrl = "~/res/icon/pencil.png";
                TriggerBox1.TriggerIcon = TriggerIcon.List;
            }
            else
            {
                // 图片地址和内置图标分别保留，取消内置图标后直接显示上次指定的铅笔图片。
                TriggerBox1.TriggerIcon = TriggerIcon.None;
            }
        }
    }
}