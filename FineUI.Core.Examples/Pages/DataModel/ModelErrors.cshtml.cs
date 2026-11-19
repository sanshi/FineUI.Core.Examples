using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;

namespace FineUI.Core.Examples.Pages.DataModel
{
    public partial class ModelErrorsModel : PageBase
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Input = new ModelErrorsInput
                {
                    CustomerCode = "C001",
                    CreditLimit = 120000m
                };
            }
        }

        [BindProperty]
        public ModelErrorsInput Input { get; set; } = new ModelErrorsInput();

        private void ValidateCustomerRules()
        {
            // 用固定编号和额度上限模拟两项独立业务规则，便于一次提交看到多个字段错误。
            // 实际应用应查询客户数据，并在真正保存时继续检查唯一性、权限及额度。
            if (string.Equals(Input.CustomerCode, "C001", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("Input.CustomerCode", "客户编号已存在。");
            }
            if (Input.CreditLimit is decimal creditLimit && creditLimit > 100000m)
            {
                ModelState.AddModelError("Input.CreditLimit", "本客户授信额度不能超过 100000。");
            }
            if (Input.IsLocked)
            {
                ModelState.AddModelError(string.Empty, "当前客户已锁定，不能修改。");
            }
        }

        private void ShowValidationResult()
        {
            if (!ModelState.IsValid)
            {
                labResult.Text = "验证未通过，请根据错误提示修改输入。";
                return;
            }
            labResult.Text = "验证通过，本页未写入数据库。";
        }

        protected void btnApplyModelErrors_Click(object sender, EventArgs e)
        {
            ValidateCustomerRules();

            // 每次提交都登记，包括本轮已通过的情况，确保范围内旧提示也会刷新。
            SimpleForm1.ApplyModelErrors(ModelState, nameof(Input));
            ShowValidationResult();
        }

        protected void btnLegacySummary_Click(object sender, EventArgs e)
        {
            ValidateCustomerRules();
            ShowValidationResult();
        }
    }

    public sealed class ModelErrorsInput
    {
        [Required(ErrorMessage = "请输入客户编号。")]
        public string CustomerCode { get; set; }

        [Required(ErrorMessage = "请输入授信额度。")]
        public decimal? CreditLimit { get; set; }

        public bool IsLocked { get; set; }
    }
}
