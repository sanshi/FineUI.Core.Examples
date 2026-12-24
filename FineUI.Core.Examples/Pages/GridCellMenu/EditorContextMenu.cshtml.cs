using System;
using System.Data;

namespace FineUI.Core.Examples.Pages.GridCellMenu
{
    public partial class EditorContextMenuModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = GetRequisitionLines();
                Grid1.DataBind();
            }
        }

        private static DataTable GetRequisitionLines()
        {
            var lines = new DataTable();
            lines.Columns.Add("Id", typeof(string));
            lines.Columns.Add("Code", typeof(string));
            lines.Columns.Add("Name", typeof(string));
            lines.Columns.Add("Spec", typeof(string));
            lines.Columns.Add("Due", typeof(DateTime));
            lines.Columns.Add("Quantity", typeof(int));
            lines.Columns.Add("Warehouse", typeof(string));
            lines.Columns.Add("Packing", typeof(string));
            lines.Columns.Add("Priority", typeof(string));

            lines.Rows.Add("r1", "A10010007", "料位计", "SE-10-450", new DateTime(2026, 12, 22),
                12, "深圳仓", "防潮,防震", "普通");
            lines.Rows.Add("r2", "A10090005", "快装式气动球阀", "DN50", new DateTime(2026, 12, 22),
                12, "上海仓", "防潮", "加急");
            lines.Rows.Add("r3", "A10090006", "快装式气动球阀", "DN80", new DateTime(2026, 12, 24),
                6, "深圳仓", "防震", "普通");
            lines.Rows.Add("r4", "A10060002", "压力表", "Y-100", new DateTime(2026, 12, 25),
                8, "苏州仓", "防震,防压", "普通");
            return lines;
        }
    }
}
