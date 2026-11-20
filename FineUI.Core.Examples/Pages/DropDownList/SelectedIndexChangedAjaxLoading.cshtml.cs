using System;
using System.Threading;

namespace FineUI.Core.Examples.Pages.DropDownList
{
    public partial class SelectedIndexChangedAjaxLoadingModel : PageBase
    {
        public void Page_Init(object sender, EventArgs e)
        {
            PageManager.Instance.AjaxLoadingType = AjaxLoadingType.Mask;
        }

        protected void DropDownList_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 演示中留出一秒观察提示，四个列表都回显本次实际改选的文字和值。
            Thread.Sleep(1000);
            var list = (FineUI.Core.DropDownList)sender;
            labResult.Text = $"选中项：{list.Text}（值：{list.SelectedValue}）";
        }
    }
}
