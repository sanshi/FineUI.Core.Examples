using System;
using System.Data;

namespace FineUI.Core.Examples.Pages.GridRowPinning
{
    public partial class PinSelectedRowsModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = GetQuotations();
                Grid1.DataBind();
            }
        }

        /// <summary>同一规格和采购数量下的供应商含税报价。每个报价单号唯一，便于分别锁定基准、备选和现货价格。</summary>
        private static DataTable GetQuotations()
        {
            var quotes = new DataTable();
            quotes.Columns.Add("QuoteNo", typeof(string));
            quotes.Columns.Add("Supplier", typeof(string));
            quotes.Columns.Add("UnitPrice", typeof(decimal));
            quotes.Columns.Add("LeadDays", typeof(int));
            quotes.Columns.Add("Terms", typeof(string));
            quotes.Columns.Add("Remark", typeof(string));

            quotes.Rows.Add("Q-001", "华东轴承", 12.80m, 7, "月结 30 天", "在供基准");
            quotes.Rows.Add("Q-002", "海宁精工", 12.45m, 10, "月结 30 天", "备选报价");
            quotes.Rows.Add("Q-003", "南通机电", 13.10m, 3, "货到付款", "现货速交");
            quotes.Rows.Add("Q-004", "湖州轴业", 12.60m, 8, "月结 30 天", "常规报价");
            quotes.Rows.Add("Q-005", "苏州精密", 12.72m, 6, "月结 45 天", "常规报价");
            quotes.Rows.Add("Q-006", "宁波传动", 12.38m, 12, "货到付款", "常规报价");
            quotes.Rows.Add("Q-007", "昆山机电", 12.92m, 5, "月结 30 天", "常规报价");
            quotes.Rows.Add("Q-008", "常州轴承", 12.56m, 9, "月结 30 天", "常规报价");
            quotes.Rows.Add("Q-009", "嘉兴传动", 12.88m, 4, "月结 30 天", "常规报价");
            quotes.Rows.Add("Q-010", "绍兴机械", 12.49m, 11, "月结 45 天", "常规报价");
            quotes.Rows.Add("Q-011", "无锡轴业", 12.70m, 7, "月结 30 天", "常规报价");
            quotes.Rows.Add("Q-012", "台州精工", 12.36m, 14, "货到付款", "常规报价");
            quotes.Rows.Add("Q-013", "金华轴承", 12.82m, 6, "月结 45 天", "常规报价");
            quotes.Rows.Add("Q-014", "上海传动", 13.18m, 2, "货到付款", "现货速交");
            quotes.Rows.Add("Q-015", "杭州精密", 12.54m, 8, "月结 30 天", "常规报价");
            quotes.Rows.Add("Q-016", "温州机电", 12.65m, 7, "月结 30 天", "常规报价");
            return quotes;
        }
    }
}
