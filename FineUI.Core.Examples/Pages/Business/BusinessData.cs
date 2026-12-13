using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

namespace FineUI.Core.Examples.Pages.Business
{
    // 业务页面按客户内部编号取资料。修改客户编码不会破坏订单关联。
    // 只把发生过变动的记录写入当前会话，访问者之间不共享可变对象。
    internal static class BusinessData
    {
        internal sealed class Customer
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Code { get; set; }
            public string Contact { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
            public bool SameAddress { get; set; }
            public string Billing { get; set; }
            public string OwnerId { get; set; }
            public string Owner { get; set; }
            public int Limit { get; set; }
            public int Used { get; set; }
            public int Requested { get; set; }
            public string Term { get; set; }
            public string Reason { get; set; }
            public bool Pending { get; set; }
            public int Revision { get; set; }
            public int Ceiling => Limit > 100000 ? 300000 : 100000;
            public string Tier => Limit > 100000 ? "战略客户" : "标准客户";
        }

        internal record Employee(string Id, string Name, string Team, string Role, string Phone, string Email, string Avatar,
            int? ServiceCustomerId = null)
        {
            // 销售员按工号关联，客服和交付人员按服务的客户关联，不改变订单销售归属。
            internal bool Handles(Customer customer) => ServiceCustomerId.HasValue
                ? ServiceCustomerId.Value == customer.Id
                : Id == customer.OwnerId;
        }

        internal static List<Employee> Employees(List<Customer> customers)
        {
            var names = customers.GroupBy(c => c.OwnerId).ToDictionary(g => g.Key, g => g.First().Owner);
            return new List<Employee>
            {
                new("S101", names["S101"], "行业销售部", "客户经理", "13800001101", "zhou.ning@example.com", "male/1.jpg"),
                new("S102", names["S102"], "渠道销售部", "渠道主管", "13800001102", "xu.ran@example.com", "female/2.jpg"),
                new("S103", names["S103"], "行业销售部", "销售主管", "13800001103", "lin.jia@example.com", "male/3.jpg"),
                new("S104", names["S104"], "渠道销售部", "渠道经理", "13800001104", "hu.min@example.com", "female/4.jpg"),
                new("S105", "方悦", "客户服务部", "服务主管", "13800001105", "fang.yue@example.com", "female/5.jpg", 1),
                new("S106", "高远", "客户服务部", "客户专员", "13800001106", "gao.yuan@example.com", "male/6.jpg", 2),
                new("S107", "沈清", "客户服务部", "售后专员", "13800001107", "shen.qing@example.com", "female/7.jpg", 3),
                new("S108", "梁辰", "客户服务部", "客户专员", "13800001108", "liang.chen@example.com", "male/8.jpg", 4),
                new("S109", "赵航", "项目交付部", "交付主管", "13800001109", "zhao.hang@example.com", "male/9.jpg", 5),
                new("S110", "罗晴", "项目交付部", "项目经理", "13800001110", "luo.qing@example.com", "female/10.jpg", 6),
                new("S111", "顾晨", "项目交付部", "实施顾问", "13800001111", "gu.chen@example.com", "male/11.jpg", 7),
                new("S112", "唐琳", "项目交付部", "项目经理", "13800001112", "tang.lin@example.com", "female/12.jpg", 8)
            };
        }

        internal sealed class Order
        {
            public string Number { get; set; }
            public int CustomerId { get; set; }
            public string Sku { get; set; }
            public string ProductName { get; set; }
            public string Product => ProductName + " " + Sku;
            public int Price { get; set; }
            public int Quantity { get; set; }
            public string Status { get; set; }
            public string Date { get; set; }
            public string Delivery { get; set; }
            public string Note { get; set; }
            public int Revision { get; set; }
            public int Month => int.Parse(Date.Substring(5, 2), CultureInfo.InvariantCulture);
            public int Quarter => (Month - 1) / 3 + 1;
            public int Amount => Price * Quantity;
            public bool Editable => Status == "待审核" || Status == "待发货";
        }

        private static Customer Seed(int id, string name, string contact, string phone, string address,
            string ownerId, string owner, int limit, int used)
        {
            return new Customer
            {
                Id = id, Code = $"C{id:000}", Name = name, Contact = contact, Phone = phone,
                Address = address, SameAddress = true, Billing = address, OwnerId = ownerId, Owner = owner,
                Limit = limit, Used = used, Requested = limit + 20000, Term = "30",
                Reason = "季度备货增加，申请调整采购额度。"
            };
        }

        internal static List<Customer> Customers(ISession session)
        {
            var samples = new Customer[]
            {
                Seed(1, "杭州远景电子", "陈晓明", "13900002101", "杭州市滨江区云创路 26 号", "S101", "周宁", 50000, 32600),
                Seed(2, "苏州嘉禾自动化", "王雅婷", "13900002102", "苏州市吴中区云创路 41 号", "S102", "许然", 120000, 78500),
                Seed(3, "南京卓远工业", "徐立", "13900002103", "南京市江宁区云创路 56 号", "S103", "林嘉", 80000, 54100),
                Seed(4, "深圳维新智控", "齐文静", "13900002104", "深圳市南山区云创路 71 号", "S104", "胡敏", 160000, 93200),
                Seed(5, "上海瀚林精工", "陆嘉", "13900002105", "上海市浦东区云创路 86 号", "S101", "周宁", 50000, 32600),
                Seed(6, "宁波华茂机电", "李桐", "13900002106", "宁波市鄞州区云创路 101 号", "S102", "许然", 120000, 78500),
                Seed(7, "合肥松川科技", "汪晨", "13900002107", "合肥市蜀山区云创路 116 号", "S103", "林嘉", 80000, 54100),
                Seed(8, "广州德威仪器", "郑芮", "13900002108", "广州市黄埔区云创路 131 号", "S104", "胡敏", 160000, 93200)
            };
            return samples.Select(c => session.GetObject<Customer>("Business.Customer." + c.Id) ?? c).ToList();
        }

        internal static List<Order> Orders(ISession session)
        {
            var products = new (string Sku, string Name, int Price)[]
            {
                ("IC-800", "工业控制器", 1280),
                ("P32", "光电传感器", 385),
                ("DA-16", "数据采集器", 1680),
                ("SD-5", "伺服驱动器", 2350),
                ("HMI-7", "触控面板", 1180),
                ("TM-08", "温度模块", 650)
            };
            string[] statuses = { "待审核", "待发货", "已发货", "已完成" };
            string[] notes = { "到货前一天联系仓库，随货附质检报告。", "分箱贴标，送至一号库。", "整单发货，附装箱清单。", "收货时间为工作日 9:00 至 17:00。" };
            var result = new List<Order>();
            // 固定演示日期。每轮轮换产品和状态，确保同一客户能查到不同阶段的订单。
            for (int i = 0; i < 48; i++)
            {
                // 前 13 笔保留每日样本，其余按九天间隔回溯，便于核对四个季度。
                int daysAgo = i <= 12 ? i : 12 + (i - 12) * 9;
                var date = new DateTime(2026, 12, 11).AddDays(-daysAgo);
                var number = $"SO{date:yyMMdd}{48 - i:00}";
                var product = products[(i + i / 8) % products.Length];
                result.Add(session.GetObject<Order>("Business.Order." + number) ?? new Order
                {
                    Number = number, CustomerId = i % 8 + 1, Sku = product.Sku, ProductName = product.Name, Price = product.Price,
                    Quantity = 10 + (i * 7 % 37), Status = statuses[(i + i / 8) % 4],
                    Date = date.ToString("yyyy-MM-dd"), Delivery = date.AddDays(7 + i % 5).ToString("yyyy-MM-dd"),
                    Note = notes[i % 4]
                });
            }
            return result;
        }

        internal static string Money(int amount) => "¥ " + amount.ToString("N0", CultureInfo.InvariantCulture);

        // 复核、通讯录和分析页使用相同的订单明细列，按客户内部编号关联最新资料。
        internal static void BindOrderLines(FineUI.Core.Grid grid, ISession session, List<Order> orders, string caption)
        {
            var customers = Customers(session).ToDictionary(c => c.Id);
            grid.Title = $"{caption}　{orders.Count} 笔　合计 {Money(orders.Sum(o => o.Amount))}";
            grid.DataSource = orders.Select(o => new
            {
                o.Number, Customer = customers[o.CustomerId].Name, o.Product, o.Quantity,
                o.Amount, o.Date, customers[o.CustomerId].Owner, o.Status
            }).ToList();
            grid.DataBind();
        }

        internal static void Save(ISession session, Customer customer)
        {
            customer.Revision++;
            session.SetObject("Business.Customer." + customer.Id, customer);
        }

        internal static void Save(ISession session, Order order)
        {
            order.Revision++;
            session.SetObject("Business.Order." + order.Number, order);
        }
    }
}
