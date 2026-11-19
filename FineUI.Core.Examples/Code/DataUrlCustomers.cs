using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace FineUI.Core.Examples.Code
{
    // 五万条记录用于模拟业务查询；真实项目应由数据库按当前用户权限完成过滤和分页。
    public static class DataUrlCustomers
    {
        private static readonly List<Customer> Customers = Enumerable.Range(1, 50000)
            .Select(number => new Customer
            {
                Id = "C" + number.ToString("D5"),
                Name = (number % 2 == 0 ? "深圳客户" : "上海客户") + number.ToString("D5"),
                Enabled = number % 97 != 0,
                Region = number % 2 == 0 ? "shenzhen" : "shanghai"
            }).ToList();

        private static IEnumerable<Customer> InScope(string source, string region, bool basic)
        {
            IEnumerable<Customer> records = basic ? Customers.Take(20) : Customers;
            if (!String.IsNullOrEmpty(source) && source != "first" && source != "second")
            {
                throw new ArgumentException("客户来源不存在。");
            }
            if (!String.IsNullOrEmpty(region) && region != "all" && region != "shanghai" && region != "shenzhen")
            {
                throw new ArgumentException("客户地区不存在。");
            }
            if (source == "second")
            {
                // 分公司只有深圳客户；同一个 C00308 也会显示分公司的名称，便于看出换源后的结果。
                records = records.Where(customer => customer.Region == "shenzhen")
                    .Select(customer => new Customer
                    {
                        Id = customer.Id,
                        Name = "分公司" + customer.Name,
                        Enabled = customer.Enabled,
                        Region = customer.Region
                    });
            }
            if (!String.IsNullOrEmpty(region) && region != "all")
            {
                records = records.Where(customer => customer.Region == region);
            }
            return records;
        }

        public static JToken Query(string query, int? pageIndex, int? pageSize, string selectedValues,
            bool basic, string source = null, string region = null)
        {
            IEnumerable<Customer> matches = InScope(source, region, basic);
            if (selectedValues != null)
            {
                JArray requested = JArray.Parse(selectedValues);
                if (requested.Count > 200 || requested.Any(value => value.Type != JTokenType.String || String.IsNullOrEmpty((string)value)))
                {
                    throw new ArgumentException("一次最多查询 200 个非空客户编号。");
                }
                var values = new HashSet<string>(requested.Values<string>(), StringComparer.Ordinal);
                matches = matches.Where(customer => values.Contains(customer.Id));
                return new JObject { ["data"] = JArray.FromObject(matches) };
            }
            if (!String.IsNullOrEmpty(query))
            {
                matches = matches.Where(customer => customer.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            // 原始记录按编号排序，范围过滤不改变顺序，避免翻页时重复或遗漏记录。
            List<Customer> filtered = matches.ToList();
            if (basic)
            {
                return JArray.FromObject(filtered);
            }
            int index = Math.Max(0, pageIndex ?? 0);
            int size = Math.Max(1, Math.Min(200, pageSize ?? 50));
            int offset = (int)Math.Min(filtered.Count, (long)index * size);
            return new JObject
            {
                ["recordCount"] = filtered.Count,
                ["data"] = JArray.FromObject(filtered.Skip(offset).Take(size))
            };
        }

        public static string ReadSelection(IEnumerable<string> values, string source = null, string region = null)
        {
            string[] selected = (values ?? Enumerable.Empty<string>()).ToArray();
            if (selected.Length == 0)
            {
                return "未选择客户";
            }
            if (selected.Length > 200)
            {
                return "一次最多读取 200 个客户";
            }
            Dictionary<string, Customer> available = InScope(source, region, false).ToDictionary(customer => customer.Id);
            var records = new List<Customer>();
            foreach (string value in selected)
            {
                Customer customer;
                if (value == null || !available.TryGetValue(value, out customer) || !customer.Enabled)
                {
                    return "客户不存在或不可选择";
                }
                records.Add(customer);
            }
            return String.Join("；", records.Select(customer => customer.Id + "：" + customer.Name));
        }

        public sealed class Customer
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public bool Enabled { get; set; }
            public string Region { get; set; }
        }
    }
}
