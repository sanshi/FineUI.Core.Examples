using System;

namespace FineUI.Core.Examples.Pages.GridMove
{
    public partial class RowSortTreeRulesModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = DirectorySortState.Load(HttpContext.Session, DirectorySortMode.ProtectCommon);
                Grid1.DataBind();
            }
        }

        protected void Page_CustomEvent(object sender, CustomEventArgs e)
        {
            if (e.EventName == "SaveDirectory")
            {
                var rows = e.EventArgumentsAsJObject?["rows"] as Newtonsoft.Json.Linq.JArray;
                bool saved = DirectorySortState.TrySave(HttpContext.Session, DirectorySortMode.ProtectCommon, rows);
                labResult.Text = saved ? "目录已保存。" : "保存失败，请刷新目录后重试。";
            }
        }
    }
}
