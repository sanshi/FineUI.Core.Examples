using System.Data;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public static class FillScheduleData
    {
        // 前两天是轮班样本，其余四天保留待安排状态，可在拖动后逐行核对结果。
        public static DataTable GetRows()
        {
            var schedule = new DataTable();
            schedule.Columns.Add("Id", typeof(string));
            schedule.Columns.Add("Day", typeof(string));
            schedule.Columns.Add("Shift", typeof(string));
            schedule.Columns.Add("Quantity", typeof(int));
            schedule.Columns.Add("Team", typeof(string));
            schedule.Columns.Add("Channel", typeof(string));

            schedule.Rows.Add("101", "周一", "早班", 10, "客服一组", "在线咨询");
            schedule.Rows.Add("102", "周二", "晚班", 20, "客服一组", "在线咨询");
            schedule.Rows.Add("103", "周三", "待安排", 0, "客服一组", "在线咨询");
            schedule.Rows.Add("104", "周四", "待安排", 0, "客服一组", "在线咨询");
            schedule.Rows.Add("105", "周五", "待安排", 0, "客服一组", "在线咨询");
            schedule.Rows.Add("106", "周六", "待安排", 0, "客服一组", "在线咨询");
            schedule.Rows.Add("107", "周日", "早班", 12, "客服二组", "售后热线");
            schedule.Rows.Add("108", "下周一", "晚班", 18, "客服二组", "售后热线");
            return schedule;
        }
    }
}
