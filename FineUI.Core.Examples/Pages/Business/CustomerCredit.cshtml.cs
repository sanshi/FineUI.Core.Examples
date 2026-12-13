using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using static FineUI.Core.Examples.Pages.Business.BusinessData;

namespace FineUI.Core.Examples.Pages.Business
{
    public partial class CustomerCreditModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CustomerPicker.DataSource = Customers(HttpContext.Session)
                    .Select(c => new { c.Id, Name = c.Name + "有限公司" }).ToList();
                CustomerPicker.DataBind();
                LoadCustomer();
            }
        }

        private static string Money(int value) => "¥ " + value.ToString("N0", CultureInfo.InvariantCulture);

        private void ClearErrors()
        {
            CustomerCode.ClearInvalid();
            ContactName.ClearInvalid();
            Mobile.ClearInvalid();
            Address.ClearInvalid();
            Billing.ClearInvalid();
            Requested.ClearInvalid();
            Term.ClearInvalid();
            Reason.ClearInvalid();
            Confirmed.ClearInvalid();
        }

        private void LoadCustomer(string feedback = "")
        {
            var customers = Customers(HttpContext.Session);
            var customer = customers.FirstOrDefault(c => c.Id.ToString() == CustomerPicker.SelectedValue) ?? customers.First();
            CustomerPicker.SelectedValue = customer.Id.ToString();
            ProfileVersion.Text = $"{customer.Id}/{customer.Revision}";
            Account.Text = $"{customer.Tier}　客户经理 {customer.Owner}";
            FullName.Text = InvoiceName.Text = customer.Name + "有限公司";
            CustomerCode.Text = customer.Code;
            ContactName.Text = customer.Contact;
            Mobile.Text = customer.Phone;
            Address.Text = customer.Address;
            SameAddress.Checked = customer.SameAddress;
            Billing.Text = customer.Billing;
            Billing.Enabled = !customer.SameAddress && !customer.Pending;
            CurrentLimit.Text = Money(customer.Limit);
            Used.Text = $"{Money(customer.Used)}　占 {customer.Used * 100.0 / customer.Limit:F1}%";
            Available.Text = Money(customer.Limit - customer.Used);
            RangeHint.Text = $"{Money(customer.Used)} 至 {Money(customer.Ceiling)}";
            Requested.Text = customer.Requested.ToString();
            Term.SelectedValue = customer.Term;
            Reason.Text = customer.Reason;
            Confirmed.Checked = customer.Pending;
            Requested.Enabled = Term.Enabled = Reason.Enabled = Confirmed.Enabled = !customer.Pending;
            // 申请沿用同一份客户档案。审批期间冻结已确认资料，撤回后再修改。
            CustomerCode.Enabled = ContactName.Enabled = Mobile.Enabled = Address.Enabled = !customer.Pending;
            SameAddress.Enabled = SaveProfile.Enabled = !customer.Pending;
            Withdraw.Hidden = !customer.Pending;
            SubmitCredit.Hidden = customer.Pending;
            ProgressText.Text = customer.Pending ? "待审批 · " + Money(customer.Requested) : "未提交";
            Feedback.Text = feedback;
            if (IsPostBack)
            {
                ClearErrors();
            }
        }

        private Customer CurrentCustomer()
        {
            var customer = Customers(HttpContext.Session).FirstOrDefault(c => c.Id.ToString() == CustomerPicker.SelectedValue);
            // 另一个窗口可能已提交申请，旧页面不能直接覆盖新记录。
            if (customer == null || ProfileVersion.Text != $"{customer.Id}/{customer.Revision}")
            {
                LoadCustomer("资料已更新，请重新核对。");
                return null;
            }
            return customer;
        }

        private bool ValidateProfile(Customer customer)
        {
            var code = CustomerCode.Text.Trim().ToUpperInvariant();
            bool valid = true;
            if (!Regex.IsMatch(code, "^[A-Z][A-Z0-9]{2,11}$"))
            {
                CustomerCode.MarkInvalid("请输入 3 至 12 位字母或数字，以字母开头。");
                valid = false;
            }
            else if (Customers(HttpContext.Session).Any(c => c.Id != customer.Id && c.Code == code))
            {
                CustomerCode.MarkInvalid("该客户编号已被使用。");
                valid = false;
            }
            if (ContactName.Text.Trim().Length is < 1 or > 24)
            {
                ContactName.MarkInvalid("请输入联系人姓名，最多 24 字。");
                valid = false;
            }
            if (!Regex.IsMatch(Mobile.Text.Trim(), "^1[3-9][0-9]{9}$"))
            {
                Mobile.MarkInvalid("请输入 11 位手机号码。");
                valid = false;
            }
            if (Address.Text.Trim().Length is < 5 or > 100)
            {
                Address.MarkInvalid("请填写完整注册地址，长度为 5 至 100 字。");
                valid = false;
            }
            if (!SameAddress.Checked && Billing.Text.Trim().Length is < 5 or > 100)
            {
                Billing.MarkInvalid("请填写完整开票地址，长度为 5 至 100 字。");
                valid = false;
            }
            return valid;
        }

        private bool ValidateApplication(Customer customer, out int amount)
        {
            bool valid = true;
            if (!int.TryParse(Requested.Text, out amount) || amount < customer.Used || amount > customer.Ceiling)
            {
                Requested.MarkInvalid($"申请总额须在 {Money(customer.Used)} 至 {Money(customer.Ceiling)} 之间。");
                valid = false;
            }
            if (Term.SelectedValue is not ("30" or "60" or "90") || (Term.SelectedValue == "90" && customer.Tier != "战略客户"))
            {
                Term.MarkInvalid("标准客户可选 30 天或 60 天，战略客户还可选 90 天。");
                valid = false;
            }
            if (Reason.Text.Trim().Length is < 5 or > 160)
            {
                Reason.MarkInvalid("请用 5 至 160 字说明申请理由。");
                valid = false;
            }
            if (!Confirmed.Checked)
            {
                Confirmed.MarkInvalid("请确认资料与金额。");
                valid = false;
            }
            return valid;
        }

        private void SaveChanges(bool submit)
        {
            var customer = CurrentCustomer();
            if (customer == null || customer.Pending)
            {
                return;
            }

            ClearErrors();
            bool valid = ValidateProfile(customer);
            int amount = 0;
            // 一次显示两组错误，避免客户先修完资料才看到授信问题。
            if (submit && !ValidateApplication(customer, out amount))
            {
                valid = false;
            }
            if (!valid)
            {
                Feedback.Text = "请修正标出的字段。";
                return;
            }

            customer.Code = CustomerCode.Text.Trim().ToUpperInvariant();
            customer.Contact = ContactName.Text.Trim();
            customer.Phone = Mobile.Text.Trim();
            customer.Address = Address.Text.Trim();
            customer.SameAddress = SameAddress.Checked;
            customer.Billing = customer.SameAddress ? customer.Address : Billing.Text.Trim();
            if (submit)
            {
                customer.Requested = amount;
                customer.Term = Term.SelectedValue;
                customer.Reason = Reason.Text.Trim();
                customer.Pending = true;
            }
            BusinessData.Save(HttpContext.Session, customer);
            if (submit)
            {
                LoadCustomer("已提交，当前额度不变。");
                return;
            }

            // 单独保存资料时保留右侧尚未提交的申请草稿。
            ProfileVersion.Text = $"{customer.Id}/{customer.Revision}";
            CustomerCode.Text = customer.Code;
            Billing.Text = customer.Billing;
            Feedback.Text = "客户资料已保存。";
        }

        protected void CustomerPicker_Changed(object sender, EventArgs e) => LoadCustomer();

        protected void Restore_Click(object sender, EventArgs e) => LoadCustomer("已恢复上次保存的资料。");

        protected void SameAddress_Changed(object sender, EventArgs e)
        {
            Billing.Enabled = !SameAddress.Checked;
            Billing.ClearInvalid();
            if (SameAddress.Checked)
            {
                Billing.Text = Address.Text;
            }
        }

        protected void SaveProfile_Click(object sender, EventArgs e) => SaveChanges(false);

        protected void SubmitCredit_Click(object sender, EventArgs e) => SaveChanges(true);

        protected void Withdraw_Click(object sender, EventArgs e)
        {
            var customer = CurrentCustomer();
            if (customer == null || !customer.Pending)
            {
                return;
            }
            customer.Pending = false;
            BusinessData.Save(HttpContext.Session, customer);
            LoadCustomer("申请已撤回，可修改后再次提交。");
        }
    }
}
