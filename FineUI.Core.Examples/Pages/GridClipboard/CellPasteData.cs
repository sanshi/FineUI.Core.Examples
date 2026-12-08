using System.Data;

namespace FineUI.Core.Examples.Pages.GridClipboard
{
    public static class CellPasteData
    {
        public static DataTable CreateOrders()
        {
            var orders = new DataTable();
            orders.Columns.Add("Id", typeof(string));
            orders.Columns.Add("Code", typeof(string));
            orders.Columns.Add("Quantity", typeof(int));
            orders.Columns.Add("Amount", typeof(decimal));
            orders.Columns.Add("Remark", typeof(string));
            orders.Columns.Add("Channel", typeof(string));

            for (int index = 1; index <= 8; index++)
            {
                orders.Rows.Add((100 + index).ToString(), "待分配-" + index, 1, 0m, "待确认", index <= 4 ? "直营网店" : "企业直采");
            }
            return orders;
        }

        public static DataTable CreateSchedule()
        {
            var schedule = new DataTable();
            schedule.Columns.Add("Id", typeof(string));
            schedule.Columns.Add("OrderNo", typeof(string));
            schedule.Columns.Add("Warehouse", typeof(string));
            schedule.Columns.Add("Shift", typeof(string));
            schedule.Columns.Add("Channel", typeof(string));
            schedule.Columns.Add("Status", typeof(string));

            for (int id = 101; id <= 108; id++)
            {
                schedule.Rows.Add(id.ToString(), "DD-" + id, "待分配", "待分配", id <= 104 ? "直营网店" : "企业直采", "待排班");
            }
            return schedule;
        }

        public static DataTable CreateInventory()
        {
            var stock = new DataTable();
            stock.Columns.Add("Id", typeof(string));
            stock.Columns.Add("Product", typeof(string));
            stock.Columns.Add("Counted", typeof(int));
            stock.Columns.Add("Book", typeof(int));
            stock.Columns.Add("Remark", typeof(string));
            stock.Columns.Add("Location", typeof(string));

            // 账面数量来自库存记录。盘点粘贴只更新实盘数量和备注，方便逐行核对差异。
            stock.Rows.Add("101", "标签纸", 10, 12, "待复核", "A 区");
            stock.Rows.Add("102", "文件夹", 20, 21, "待复核", "A 区");
            stock.Rows.Add("103", "记号笔", 30, 31, "待复核", "A 区");
            stock.Rows.Add("104", "装订夹", 35, 35, "已核对", "B 区");
            stock.Rows.Add("105", "快递袋", 48, 50, "待复核", "B 区");
            stock.Rows.Add("106", "封箱胶带", 24, 24, "已核对", "B 区");
            stock.Rows.Add("107", "凭证盒", 13, 15, "待复核", "C 区");
            stock.Rows.Add("108", "热敏纸", 21, 21, "已核对", "C 区");
            return stock;
        }
    }
}
