using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace FineUI.Core.Examples.Pages.Grid
{
    public partial class RowCommandSharedOperationModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Grid1.DataSource = DataSourceUtil.GetDataTable();
                Grid1.DataBind();
            }
        }

        [CheckPower("Preview")]
        protected void Grid1_Preview(object sender, GridRowCommandEventArgs e)
        {
            Preview("行 ID " + e.RowID);
        }

        [CheckPower("Preview")]
        protected void btnPreviewAll_Click(object sender, EventArgs e)
        {
            Preview("全部记录");
        }

        [CheckPower("Publish")]
        protected void btnPublish_Click(object sender, EventArgs e)
        {
            labResult.Text = "已发布";
        }

        // 权限在两个回发入口分别检查。普通方法只负责业务逻辑，直接调用时不会再次授权。
        private void Preview(string scope)
        {
            labResult.Text = "预览范围：" + scope;
        }

        // 示例账号只有预览权限。实际应用应根据当前登录用户和权限服务判断。
        private sealed class CheckPowerAttribute : RazorFormsEventAuthorizeAttribute
        {
            private readonly string name;

            public CheckPowerAttribute(string name)
            {
                this.name = name;
            }

            public override Task<bool> AuthorizeAsync(HttpContext context)
            {
                return Task.FromResult(name == "Preview");
            }
        }
    }
}
