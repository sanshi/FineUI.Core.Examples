using System;
using System.Linq;

namespace FineUI.Core.Examples.Pages.DataList
{
    public partial class DataListDataBindModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DataList1.DataSource = new[]
                {
                    new { Id = "beijing", Name = "北京" },
                    new { Id = "shanghai", Name = "上海" },
                    new { Id = "guangzhou", Name = "广州" }
                };
                DataList1.DataBind();
            }
        }

        protected void btnReload_Click(object sender, EventArgs e)
        {
            DataList1.LoadData(
                new DataListItem("广州", "guangzhou"),
                new DataListItem("上海", "shanghai"),
                new DataListItem("北京", "beijing"));
            hfLoadedCount.Text = "0";
            btnAppend.Enabled = true;
            btnAppend.Text = "加载更多";
            labResult.Text = "数据数量：3";
        }

        protected void btnAppend_Click(object sender, EventArgs e)
        {
            int loadedCount;
            if (!int.TryParse(hfLoadedCount.Text, out loadedCount))
            {
                return;
            }

            var remainingCities = new[]
            {
                new DataListItem("深圳", "shenzhen"),
                new DataListItem("杭州", "hangzhou"),
                new DataListItem("南京", "nanjing")
            };
            if (loadedCount < 0 || loadedCount >= remainingCities.Length)
            {
                return;
            }

            // 每次最多取两个城市，最后一批只剩南京，按实际追加的数量推进。
            var nextCities = remainingCities.Skip(loadedCount).Take(2).ToArray();
            loadedCount += nextCities.Length;
            DataList1.AppendData(nextCities);
            hfLoadedCount.Text = loadedCount.ToString();
            labResult.Text = "数据数量：" + (3 + loadedCount);
            if (loadedCount == remainingCities.Length)
            {
                btnAppend.Text = "全部加载完毕";
                btnAppend.Enabled = false;
            }
        }
    }
}
