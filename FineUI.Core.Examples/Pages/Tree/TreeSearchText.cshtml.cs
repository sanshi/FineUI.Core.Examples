using System;

namespace FineUI.Core.Examples.Pages.Tree
{
    public partial class TreeSearchTextModel : PageBase
    {
        protected void btnRead_Click(object sender, EventArgs e)
        {
            string keyword = Tree1.SearchText;
            labResult.Text = "当前关键词：" + (string.IsNullOrEmpty(keyword) ? "（空）" : keyword);
        }

        protected void btnSet_Click(object sender, EventArgs e)
        {
            Tree1.SearchText = "陈庄";
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Tree1.SearchText = string.Empty;
        }
    }
}
