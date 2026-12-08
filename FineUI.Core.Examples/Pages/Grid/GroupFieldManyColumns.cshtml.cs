using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.Pages.Grid
{
    public partial class GroupFieldManyColumnsModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                foreach (var column in MonthlyReport.CreateColumns())
            {
                Grid1.Columns.Add(column);
            }
                Grid1.DataSource = MonthlyReport.CreateRows();
                Grid1.DataBind();
            }
        }

        protected void btnCheckColumns_Click(object sender, EventArgs e)
        {
            // 这些列只在首次加载时创建；普通回发必须能读到完整列树，而不只是模板中的序号列。
            int leafCount = Grid1.AllColumns.Count(column => column is not GroupField);
            ShowNotify($"顶层列：{Grid1.Columns.Count}，叶子列：{leafCount}");
        }
    }
}
