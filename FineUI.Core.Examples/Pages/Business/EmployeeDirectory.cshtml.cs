using System;
using System.Collections.Generic;
using System.Linq;
using static FineUI.Core.Examples.Pages.Business.BusinessData;

namespace FineUI.Core.Examples.Pages.Business
{
    public partial class EmployeeDirectoryModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTeam();
            }
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            // 点击员工卡片时沿用上次筛选，避免把尚未提交的文字当作新条件。
            hfAppliedKeyword.Text = SearchStaff.Text.Trim();
            // 切换部门也确认了搜索词。同步输入框的比较基准，随后用键盘删空仍可触发失焦搜索。
            if (sender == Department)
            {
                SearchStaff.Text = hfAppliedKeyword.Text;
            }

            BindTeam(Staff.SelectedRowID);
        }

        protected void Staff_RowClick(object sender, GridRowEventArgs e)
        {
            BindTeam(e.RowID);
        }

        private void BindTeam(string selected = null)
        {
            var customers = Customers(HttpContext.Session);
            var byId = customers.ToDictionary(c => c.Id);
            var orders = BusinessData.Orders(HttpContext.Session);
            string query = hfAppliedKeyword.Text;
            string team = Department.SelectedValue;
            var employees = Employees(customers).Where(p =>
                (string.IsNullOrEmpty(team) || p.Team == team) &&
                new[] { p.Id, p.Name, p.Phone, p.Email, p.Role }.Any(s => s.Contains(query, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            StaffCount.Text = $"共 {employees.Count} 人";

            // 每次都从筛选后的员工中选取，避免空列表旁保留上一个人的联系方式。
            var current = employees.FirstOrDefault(p => p.Id == selected) ?? employees.FirstOrDefault();
            var assignments = employees.ToDictionary(p => p.Id,
                p => orders.Where(o => p.Handles(byId[o.CustomerId])).ToList());
            Staff.DataSource = employees.Select(p => new
            {
                p.Id, p.Name, p.Team, p.Role, p.Phone, p.Avatar,
                Count = assignments[p.Id].Count, Sales = Money(assignments[p.Id].Sum(o => o.Amount))
            }).ToList();
            Staff.DataBind();
            Staff.SelectedRowID = current?.Id ?? "";

            Person.Text = current == null ? "暂无匹配员工" : $"{current.Name} · {current.Id}";
            Phone.Text = current?.Phone ?? "";
            Email.Text = current?.Email ?? "";
            Accounts.Text = current == null ? "" : string.Join("、", customers.Where(current.Handles).Select(c => c.Name));
            var rows = current == null ? new List<Order>() : assignments[current.Id];
            string title = current == null ? "关联订单" : current.Name + (current.ServiceCustomerId.HasValue ? "跟进的订单" : "的订单");
            BindOrderLines(Details, HttpContext.Session, rows, title);
        }
    }
}
