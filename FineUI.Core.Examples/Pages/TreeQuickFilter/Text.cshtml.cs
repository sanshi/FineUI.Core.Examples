using System;

namespace FineUI.Core.Examples.Pages.TreeQuickFilter
{
    public partial class TextModel : PageBase
    {
        protected void btnRead_Click(object sender, EventArgs e)
        {
            string keyword = Tree1.QuickFilterText;
            labResult.Text = "当前关键词：" + (string.IsNullOrEmpty(keyword) ? "（空）" : keyword);
        }

        protected void btnSet_Click(object sender, EventArgs e)
        {
            Tree1.QuickFilterText = "陈庄";
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Tree1.QuickFilterText = string.Empty;
        }
    }
}
