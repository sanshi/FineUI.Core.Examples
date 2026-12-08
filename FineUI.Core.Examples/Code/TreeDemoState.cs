using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FineUI.Core.Examples
{
    // 可接收地点的目录由示例数据确定。浏览器只提交标题和子项顺序的差异，后台保留整份已确认状态。
    internal static class TreeDemoState
    {
        private static readonly string[] Folders = { "china", "henan", "anhui", "hefei" };

        public static JObject Initial(bool moving)
        {
            return new JObject
            {
                ["version"] = 0,
                ["titles"] = new JObject
                {
                    ["china"] = moving ? "常用地点" : "中国", ["henan"] = moving ? "河南收藏" : "河南省",
                    ["anhui"] = moving ? "安徽收藏" : "安徽省", ["zhumadian"] = "驻马店市",
                    ["luohe"] = "漯河市", ["hefei"] = "合肥市", ["golden"] = "金色池塘小区"
                },
                ["orders"] = new JObject
                {
                    ["china"] = new JArray("henan", "anhui"), ["henan"] = new JArray("zhumadian", "luohe"),
                    ["anhui"] = new JArray("hefei"), ["hefei"] = new JArray("golden")
                }
            };
        }

        public static string ForScript(JObject state)
        {
            return JsonConvert.SerializeObject(state, new JsonSerializerSettings { StringEscapeHandling = StringEscapeHandling.EscapeHtml });
        }

        public static JObject Apply(JObject previous, JObject changes, int version, bool moving)
        {
            if (changes == null || !(changes["renamed"] is JArray names) || !(changes["childOrders"] is JArray parents)
                || (moving ? names.Count != 0 : parents.Count != 0))
            {
                return null;
            }

            // 在副本上完成整批校验。跨组时源、目标两组一起生效，失败时原树仍完整。
            var result = (JObject)previous.DeepClone();
            var titles = (JObject)result["titles"];
            var orders = (JObject)result["orders"];
            var seen = new HashSet<string>();
            foreach (var name in names)
            {
                if (!(name is JObject) || name["id"]?.Type != JTokenType.String || name["text"]?.Type != JTokenType.String)
                {
                    return null;
                }
                string id = (string)name["id"];
                string text = (string)name["text"];
                if (titles.Property(id) == null || !seen.Add(id) || string.IsNullOrWhiteSpace(text) || text.Length > 100)
                {
                    return null;
                }
                titles[id] = text;
            }

            seen.Clear();
            foreach (var parent in parents)
            {
                if (!(parent is JObject) || !(parent["childIds"] is JArray ids))
                {
                    return null;
                }
                if (parent["parentId"]?.Type == JTokenType.Null)
                {
                    // 本示例公开一个顶层目录；只有整个根序列仍为原目录时才能保存。
                    if (!seen.Add("") || !JToken.DeepEquals(ids, new JArray("china")))
                    {
                        return null;
                    }
                    continue;
                }
                if (parent["parentId"]?.Type != JTokenType.String)
                {
                    return null;
                }
                string id = (string)parent["parentId"];
                if (!Folders.Contains(id) || !seen.Add(id) || ids.Any(child => child.Type != JTokenType.String))
                {
                    return null;
                }
                orders[id] = ids.DeepClone();
            }

            // 从根走一次，每个节点须恰好出现一次。这同时排除环、重复、未知节点和从原分支遗漏的地点。
            var visited = new HashSet<string>();
            if (!Visit("china", titles, orders, visited) || visited.Count != titles.Count)
            {
                return null;
            }
            if (JToken.DeepEquals(previous, result))
            {
                return result;
            }
            if (version != (int)previous["version"])
            {
                return null;
            }
            result["version"] = version + 1;
            return result;
        }

        private static bool Visit(string id, JObject titles, JObject orders, HashSet<string> visited)
        {
            if (titles.Property(id) == null || !visited.Add(id))
            {
                return false;
            }
            var children = orders[id] as JArray;
            return children == null || children.All(child => Visit((string)child, titles, orders, visited));
        }
    }
}
