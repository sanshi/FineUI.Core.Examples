using System;

namespace FineUI.Core.Examples.Pages.Button
{
    public partial class HiddenClientStateModel : PageBase
    {
        protected void btnReadOnServer_Click(object sender, EventArgs e)
        {
            ShowNotify($"初始隐藏按钮：{GetVisibilityText(TargetButton)}；初始显示按钮：{GetVisibilityText(btnInitiallyVisible)}；"
                + $"服务端改动按钮：{GetVisibilityText(btnServerChanged)}；重写导出控件：{GetVisibilityText(labInitiallyHidden)}");
        }

        protected void btnHideOnServer_Click(object sender, EventArgs e)
        {
            btnServerChanged.Hidden = true;
        }

        private static string GetVisibilityText(Component component)
        {
            return component.Hidden ? "隐藏" : "显示";
        }
    }
}
