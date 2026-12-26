using System;

namespace FineUI.Core.Examples.Pages.GridTree
{
    public partial class RowCommandHoverModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = new[]
                {
                    new { Id = "device-a1", ParentId = "0", Sequence = "A1", Name = "单螺杆喂料机", Code = "LW-80", Quantity = 1, Remark = "" },
                    new { Id = "device-a2", ParentId = "0", Sequence = "A2", Name = "双螺杆失重式喂料机", Code = "LW-30", Quantity = 1, Remark = "" },
                    new { Id = "seal", ParentId = "device-a2", Sequence = "A2-01", Name = "不锈钢密封件", Code = "BJ-01", Quantity = 1, Remark = "" },
                    new { Id = "scale", ParentId = "device-a2", Sequence = "A2-02", Name = "动态称重模块", Code = "BJ-02", Quantity = 1, Remark = "" },
                    new { Id = "motor-a", ParentId = "device-a2", Sequence = "A2-03", Name = "伺服电机模块", Code = "M-03", Quantity = 2, Remark = "" },
                    new { Id = "drive", ParentId = "motor-a", Sequence = "A2-03-01", Name = "驱动器", Code = "DR-10", Quantity = 2, Remark = "" },
                    new { Id = "cable", ParentId = "drive", Sequence = "A2-03-01-01", Name = "耐油屏蔽通讯连接电缆与工业级防水接头套装", Code = "XL-05", Quantity = 2, Remark = "" },
                    new { Id = "device-b", ParentId = "0", Sequence = "B1", Name = "计量生产线", Code = "LW-16", Quantity = 1, Remark = "" },
                    new { Id = "motor-b", ParentId = "device-b", Sequence = "B1-01", Name = "伺服电机模块", Code = "M-03", Quantity = 1, Remark = "" }
                };
                Grid1.DataBind();
            }
        }
    }
}
