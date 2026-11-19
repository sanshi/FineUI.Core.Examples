using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;

namespace FineUI.Core.Examples.Pages.DataModel
{
    public partial class ModelVersionConflictModel : PageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadedVersion = LatestVersion;
                Input = ReadDemoRecord();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ShowVersions();
            }
        }

        private const string VersionSessionKey = "ModelVersionConflict.LatestVersion";

        [BindProperty]
        public ModelVersionConflictInput Input { get; set; }

        [HiddenProperty]
        public int LoadedVersion { get; set; }

        // 用服务器会话模拟数据库中的最新版本。例如页面仍持有版本 1，后台可以已更新到版本 2。
        private int LatestVersion => HttpContext.Session.GetInt32(VersionSessionKey) ?? 1;

        private static ModelVersionConflictInput ReadDemoRecord()
        {
            return new ModelVersionConflictInput { CustomerCode = "C002", CreditLimit = 80000m };
        }

        private void ShowVersions()
        {
            labVersions.Text = $"打开时的版本：{LoadedVersion}，服务器版本：{LatestVersion}";
        }

        protected void btnSimulateUpdate_Click(object sender, EventArgs e)
        {
            ModelState.Clear();
            HttpContext.Session.SetInt32(VersionSessionKey, LatestVersion + 1);
            ShowVersions();
            labResult.Text = "服务器版本已更新，当前输入仍保留。";
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (LoadedVersion != LatestVersion)
            {
                // 版本过期影响整条记录，用空键登记，让用户重新加载资料后再提交。
                ModelState.AddModelError(string.Empty, "客户资料已被其他用户更新，请重新加载后再提交。");
            }

            SimpleForm1.ApplyModelErrors(ModelState, nameof(Input));
            if (!ModelState.IsValid)
            {
                return;
            }

            labResult.Text = "版本检查通过，本页未写入数据库。";
        }

        protected void btnReloadRecord_Click(object sender, EventArgs e)
        {
            ModelState.Clear();
            LoadedVersion = LatestVersion;
            Input = ReadDemoRecord();
            tbxCustomerCode.Text = Input.CustomerCode;
            nbxCreditLimit.Text = Input.CreditLimit.ToString(CultureInfo.InvariantCulture);
            ShowVersions();
            labResult.Text = "已重新加载客户资料。";
        }
    }

    public sealed class ModelVersionConflictInput
    {
        public string CustomerCode { get; set; }
        public decimal CreditLimit { get; set; }
    }
}
