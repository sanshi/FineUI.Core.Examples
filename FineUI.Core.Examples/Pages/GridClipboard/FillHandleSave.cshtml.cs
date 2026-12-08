using System;
using System.Data;
using Newtonsoft.Json.Linq;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public partial class FillHandleSaveModel : PageBase
    {
        private const string SessionKey = "GridClipboard.FillHandleSave.Schedule";
        private static readonly string[] EditableFields = { "Shift", "Quantity" };

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = GetSchedule();
                Grid1.DataBind();
            }
        }

        private DataTable GetSchedule()
        {
            var saved = HttpContext.Session.GetObject<DataTable>(SessionKey);
            if (saved != null)
            {
                return saved;
            }

            return FillScheduleData.GetRows();
        }

        protected void Grid1_AfterEdit(object sender, EventArgs e)
        {
            var changes = Grid1.GetModifiedData();
            var schedule = GetSchedule().Copy();
            schedule.PrimaryKey = new[] { schedule.Columns["Id"] };
            int dayCount = 0;
            int cellCount = 0;

            // 按工作日标识保存变动的班次和计划单量，周一、周二的来源格不参与这次更新。
            foreach (JObject change in changes)
            {
                var day = schedule.Rows.Find(change.Value<string>("id"));
                var values = change["values"] as JObject;
                if (day == null || values == null || change.Value<string>("status") != "modified")
                {
                    continue;
                }

                foreach (string field in EditableFields)
                {
                    JToken value;
                    if (values.TryGetValue(field, out value))
                    {
                        day[field] = value.ToObject(schedule.Columns[field].DataType);
                        cellCount++;
                    }
                }
                dayCount++;
            }

            HttpContext.Session.SetObject(SessionKey, schedule);
            Grid1.DataSource = schedule;
            Grid1.DataBind();
            labResult.Text = string.Format("保存结果：已保存 {0} 天排班、{1} 个单元格。", dayCount, cellCount);
        }
    }
}
