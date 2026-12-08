using System;

namespace FineUI.Core.Examples.Pages.GridMove
{
    public partial class RowSortTreeReparentModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = DirectorySortState.Load(HttpContext.Session, DirectorySortMode.Reparent);
                Grid1.DataBind();
            }
        }

        protected void Page_CustomEvent(object sender, CustomEventArgs e)
        {
            if (e.EventName == "SaveDirectory")
            {
                var rows = e.EventArgumentsAsJObject?["rows"] as Newtonsoft.Json.Linq.JArray;
                bool saved = DirectorySortState.TrySave(HttpContext.Session, DirectorySortMode.Reparent, rows);
                FineUI.Core.PageContext.InvokeFunction("completeDirectorySave", saved);
            }
        }
    }
}
