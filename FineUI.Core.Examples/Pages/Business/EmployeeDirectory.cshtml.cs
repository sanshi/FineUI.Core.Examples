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
            BindTeam(Staff.SelectedRowID);
        }

        protected void Staff_RowClick(object sender, GridRowEventArgs e)
        {
            BindTeam(e.RowID);
        }

        private void BindTeam(string selected = null)
        {
            var customers = Customers(HttpContext.Session);
            var owners = customers.ToDictionary(c => c.Id, c => c.OwnerId);
            var orders = BusinessData.Orders(HttpContext.Session).ToLookup(o => owners[o.CustomerId]);
            string query = SearchStaff.Text.Trim();
            string team = Department.SelectedValue;
            var employees = Employees(customers).Where(p =>
                (string.IsNullOrEmpty(team) || p.Team == team) &&
                new[] { p.Id, p.Name, p.Phone, p.Email, p.Role }.Any(s => s.Contains(query, StringComparison.OrdinalIgnoreCase))
            ).ToList();

            // 每次都从筛选后的员工中选取，避免空列表旁保留上一个人的联系方式。
            var current = employees.FirstOrDefault(p => p.Id == selected) ?? employees.FirstOrDefault();
            Staff.DataSource = employees.Select(p => new
            {
                p.Id, p.Name, p.Team, p.Role, p.Phone, p.Avatar,
                Count = orders[p.Id].Count(), Sales = Money(orders[p.Id].Sum(o => o.Amount))
            }).ToList();
            Staff.DataBind();
            Staff.SelectedRowID = current?.Id ?? "";

            Person.Text = current == null ? "暂无匹配员工" : $"{current.Name} · {current.Id}";
            Phone.Text = current?.Phone ?? "";
            Email.Text = current?.Email ?? "";
            Accounts.Text = string.Join("、", customers.Where(c => c.OwnerId == current?.Id).Select(c => c.Name));
            var rows = current == null ? new List<Order>() : orders[current.Id].ToList();
            BindOrderLines(Details, HttpContext.Session, rows, current == null ? "负责订单" : current.Name + "的订单");
        }
    }
}
