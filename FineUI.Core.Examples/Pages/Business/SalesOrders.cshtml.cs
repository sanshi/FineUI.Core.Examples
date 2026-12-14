using System;
using System.Globalization;
using System.Linq;
using static FineUI.Core.Examples.Pages.Business.BusinessData;

namespace FineUI.Core.Examples.Pages.Business
{
    public partial class SalesOrdersModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var owners = Customers(HttpContext.Session)
                    .Select(c => new { Id = c.OwnerId, Name = c.Owner }).Distinct().ToList();

                FilterOwner.DataSource = owners;
                FilterOwner.DataBind();
                BindOrders();
            }
        }

        private static string Money(int amount) => "¥ " + amount.ToString("N0", CultureInfo.InvariantCulture);

        private void BindOrders(string selected = null)
        {
            var customers = Customers(HttpContext.Session).ToDictionary(c => c.Id);
            var keyword = hfAppliedKeyword.Text;
            var status = FilterStatus.SelectedValue;
            var owner = FilterOwner.SelectedValue;
            var matches = BusinessData.Orders(HttpContext.Session).Where(order =>
            {
                var customer = customers[order.CustomerId];
                return (string.IsNullOrEmpty(status) || order.Status == status)
                    && (string.IsNullOrEmpty(owner) || customer.OwnerId == owner)
                    && (order.Number.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                        || customer.Name.Contains(keyword) || order.Product.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            });
            // 先按原始日期或金额排序，再分页。金额列显示的千分位分隔符不参与比较。
            bool ascending = Orders.SortDirection == "ASC";
            if (Orders.SortField == "Amount")
            {
                matches = ascending ? matches.OrderBy(o => o.Amount) : matches.OrderByDescending(o => o.Amount);
            }
            else
            {
                matches = ascending ? matches.OrderBy(o => o.Date) : matches.OrderByDescending(o => o.Date);
            }
            var rows = matches.ToList();

            // 按金额排序时，改数量可能会让该笔订单移到另一页。先确定新位置再绑定。
            int index = rows.FindIndex(o => o.Number == selected);
            int page = index >= 0 ? index / Orders.PageSize : Orders.PageIndex;
            Orders.PageIndex = Math.Clamp(page, 0, Math.Max(0, rows.Count - 1) / Orders.PageSize);
            var visible = rows.Skip(Orders.PageIndex * Orders.PageSize).Take(Orders.PageSize).ToList();
            Orders.Title = $"销售订单  ·  {rows.Count} 笔　合计 {Money(rows.Sum(o => o.Amount))}";
            Orders.RecordCount = rows.Count;
            Orders.DataSource = visible.Select(o => new
            {
                o.Number, Customer = customers[o.CustomerId].Name, Amount = o.Amount.ToString("N0", CultureInfo.InvariantCulture),
                o.Status, o.Date, customers[o.CustomerId].Owner, o.Product
            }).ToList();
            Orders.DataBind();
            var current = index >= 0 ? rows[index] : visible.FirstOrDefault();
            Orders.SelectedRowID = current?.Number ?? "";
            BindDetails(current, current == null ? null : customers[current.CustomerId]);
        }

        private void BindDetails(Order order, Customer customer)
        {
            bool editable = order?.Editable == true;
            Details.Title = order == null ? "暂无匹配订单" : $"{order.Number}  ·  {order.Status}";
            OrderKey.Text = order?.Number ?? "";
            OrderVersion.Text = order?.Revision.ToString() ?? "";
            PriceValue.Text = order?.Price.ToString() ?? "";
            Company.Text = customer == null ? "" : $"{customer.Code}  {customer.Name}";
            CreditInfo.Text = customer == null ? "" : Money(customer.Limit - customer.Used)
                + (customer.Pending ? "　申请待审批" : "");
            Contact.Text = customer == null ? "" : $"{customer.Contact}  {customer.Phone}";
            SalesRep.Text = customer?.Owner ?? "";
            Product.Text = order?.Product ?? "";
            UnitPrice.Text = order == null ? "" : Money(order.Price);
            Quantity.Text = order?.Quantity.ToString() ?? "";
            Total.Text = order == null ? "" : Money(order.Amount);
            Delivery.Text = order?.Delivery ?? "";
            Note.Text = order?.Note ?? "";
            Quantity.Enabled = Note.Enabled = SaveOrder.Enabled = CancelEdit.Enabled = editable;
            OrderFeedback.Text = order != null && !editable ? "仅供查看" : "";
            if (IsPostBack)
            {
                Quantity.ClearInvalid();
                Note.ClearInvalid();
                // 以本次加载的订单为准，供前端判断是否还有未保存的修改。
                Details.ClearDirty();
            }
        }

        private Order FindOrder(string number) =>
            BusinessData.Orders(HttpContext.Session).FirstOrDefault(o => o.Number == number);

        private void LoadOrder(string number)
        {
            var order = FindOrder(number);
            var customer = Customers(HttpContext.Session).FirstOrDefault(c => c.Id == order?.CustomerId);
            BindDetails(order, customer);
        }

        protected void Orders_RowClick(object sender, GridRowEventArgs e)
        {
            // 再点当前行的其他单元格时保留未保存的改动。
            if (e.RowID != OrderKey.Text)
            {
                LoadOrder(e.RowID);
            }
        }

        protected void Orders_PageChanged(object sender, GridPageEventArgs e) => BindOrders();

        protected void Filters_Changed(object sender, EventArgs e)
        {
            // 记录生效的关键词，供翻页、排序和保存后重新查询时使用。
            hfAppliedKeyword.Text = Keyword.Text.Trim();
            Orders.PageIndex = 0;
            BindOrders();
        }

        protected void Orders_Sort(object sender, GridSortEventArgs e)
        {
            Orders.PageIndex = 0;
            BindOrders();
        }

        protected void CancelEdit_Click(object sender, EventArgs e) => LoadOrder(OrderKey.Text);

        protected void SaveOrder_Click(object sender, EventArgs e)
        {
            var order = FindOrder(OrderKey.Text);
            if (order == null || !order.Editable || order.Revision.ToString() != OrderVersion.Text)
            {
                BindOrders(OrderKey.Text);
                OrderFeedback.Text = "请核对最新订单";
                return;
            }

            // 只接受数量和交付要求，单价、状态及客户均从原订单读取。
            if (!int.TryParse(Quantity.Text, out int quantity) || quantity < 1 || quantity > 999)
            {
                Quantity.MarkInvalid("请输入 1 至 999 之间的整数。");
                return;
            }
            if (Note.Text.Length > 120)
            {
                Note.MarkInvalid("交付要求不能超过 120 字。");
                return;
            }

            order.Quantity = quantity;
            order.Note = Note.Text.Trim();
            BusinessData.Save(HttpContext.Session, order);
            BindOrders(order.Number);
            OrderFeedback.Text = "已保存";
        }
    }
}
