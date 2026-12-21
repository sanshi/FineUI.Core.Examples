using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.Pages.Grid
{
    public partial class RowExpanderGridModel : PageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            // 展开行时浏览器才创建明细表，提前加载它按网址读取成绩所需的脚本。
            PageManager.Instance.RequireModules(ClientModule.GridDataUrl);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = DataSourceUtil.GetDataTable();
                Grid1.DataBind();
            }
        }



    }
}