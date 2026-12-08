using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;

namespace FineUI.Core.Examples.Pages.TreeMove
{
    public partial class SaveNodeOrderModel : PageBase
    {
        private const string Topic = "TreeMove.Changes";

        public string SavedStateJson => TreeDemoState.ForScript(TreeDemoStore.Read(HttpContext.Session, Topic, true));

        protected void Page_CustomEvent(object sender, CustomEventArgs e)
        {
            if (e.EventName != "SaveTreeChanges")
            {
                return;
            }
            var value = e.EventArgumentsAsJObject?["version"];
            int version = value?.Type == JTokenType.Integer && int.TryParse(value.ToString(), out int parsed) ? parsed : -1;
            var next = TreeDemoStore.Save(HttpContext.Session, Topic, true, Tree1.GetModifiedData(), version);
            int confirmedVersion = next == null ? -1 : (int)next["version"];
            FineUI.Core.PageContext.InvokeFunction("completeTreeSave", confirmedVersion);
        }
    }
}
