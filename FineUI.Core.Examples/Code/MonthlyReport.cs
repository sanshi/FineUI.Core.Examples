using System;
using System.Collections.Generic;
using System.Data;

namespace FineUI.Core.Examples
{
    // 多表头与列配置示例共用同一张月度报表。稳定的组标识可以区分不同月份下同名的发货、开票列。
    internal static class MonthlyReport
    {
        // 分组内部使用混合列宽，覆盖跨列分配时的累积舍入。
        private static readonly int[] LEAF_WIDTHS = { 70, 100, 110, 150 };
        // 叶子列表头文本：每月「发货」分组用全部 18 个，「开票」分组用前 17 个
        private static readonly string[] SubLeafNames = new string[]
        {
            "金额", "数量", "单价", "去年同期", "去年变化率", "环比", "本年累计", "累计占比", "完成率", "目标", "差额", "预测", "实际", "偏差", "均价", "折扣", "税额", "备注"
        };

        public static List<GridColumn> CreateColumns()
        {
            List<GridColumn> columns = new List<GridColumn>();

            // 前 5 列为锁定列：客户编号 / 客户名称 / 产品 / 期初 / 期末
            columns.Add(CreateLockedField("客户编号", "khbh", 90));
            columns.Add(CreateLockedField("客户名称", "khmc", 150));
            columns.Add(CreateLockedField("产品", "product", 100));
            columns.Add(CreateLockedField("期初", "qc", 90));
            columns.Add(CreateLockedField("期末", "qm", 90));

            // 12 个月，每月一个分组，月下再分「发货 / 开票」两个子分组
            for (int mo = 1; mo <= 12; mo++)
            {
                GroupField fhGroup = new GroupField();
                fhGroup.ColumnID = "m" + mo + "_fh";
                fhGroup.HeaderText = "发货";
                fhGroup.TextAlign = TextAlign.Center;
                for (int i = 0; i < 18; i++)
                {
                    fhGroup.Columns.Add(CreateLeafField(SubLeafNames[i], "m" + mo + "_fh_" + i, i));
                }

                GroupField kpGroup = new GroupField();
                kpGroup.ColumnID = "m" + mo + "_kp";
                kpGroup.HeaderText = "开票";
                kpGroup.TextAlign = TextAlign.Center;
                for (int j = 0; j < 17; j++)
                {
                    kpGroup.Columns.Add(CreateLeafField(SubLeafNames[j], "m" + mo + "_kp_" + j, j));
                }

                GroupField monthGroup = new GroupField();
                monthGroup.ColumnID = "m" + mo;
                monthGroup.HeaderText = mo + "月";
                monthGroup.TextAlign = TextAlign.Center;
                monthGroup.Columns.Add(fhGroup);
                monthGroup.Columns.Add(kpGroup);

                columns.Add(monthGroup);
            }

            return columns;
        }

        private static RenderField CreateLockedField(string headerText, string dataField, int width)
        {
            RenderField field = new RenderField();
            field.HeaderText = headerText;
            field.ColumnID = dataField;
            field.DataField = dataField;
            field.Width = width;
            field.EnableLock = true;
            field.Locked = true;
            return field;
        }

        private static RenderField CreateLeafField(string headerText, string dataField, int leafIndex)
        {
            RenderField field = new RenderField();
            field.HeaderText = headerText;
            field.ColumnID = dataField;
            field.DataField = dataField;
            field.Width = LEAF_WIDTHS[leafIndex % LEAF_WIDTHS.Length];
            field.TextAlign = TextAlign.Right;
            return field;
        }

        public static DataTable CreateRows()
        {
            DataTable table = new DataTable();
            table.Columns.Add(new DataColumn("Id", typeof(int)));
            table.Columns.Add(new DataColumn("khbh", typeof(string)));
            table.Columns.Add(new DataColumn("khmc", typeof(string)));
            table.Columns.Add(new DataColumn("product", typeof(string)));
            table.Columns.Add(new DataColumn("qc", typeof(double)));
            table.Columns.Add(new DataColumn("qm", typeof(double)));
            for (int mo = 1; mo <= 12; mo++)
            {
                for (int i = 0; i < 18; i++)
                {
                    table.Columns.Add(new DataColumn(String.Format("m{0}_fh_{1}", mo, i), typeof(double)));
                }
                for (int i = 0; i < 17; i++)
                {
                    table.Columns.Add(new DataColumn(String.Format("m{0}_kp_{1}", mo, i), typeof(double)));
                }
            }

            Random rd = new Random();
            for (int r = 0; r < 20; r++)
            {
                DataRow row = table.NewRow();
                row["Id"] = 100 + r;
                row["khbh"] = "HT0100" + (r % 5 + 1);
                row["khmc"] = "客户" + r;
                row["product"] = "产品" + (r % 8);
                // 期初、期末与所有月份字段都填随机数值
                for (int c = 4; c < table.Columns.Count; c++)
                {
                    row[c] = Math.Round(rd.NextDouble() * 5000, 2);
                }

                table.Rows.Add(row);
            }

            return table;
        }
    }
}
