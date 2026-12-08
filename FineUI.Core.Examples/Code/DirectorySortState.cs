using System.Collections.Generic;
using System.Data;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Http;

namespace FineUI.Core.Examples
{
    internal enum DirectorySortMode
    {
        SameParent,
        Reparent,
        ProtectCommon
    }

    // 三个页面各自保存一份目录顺序和归属。文件名、类型、大小和日期始终来自后台原始目录。
    internal static class DirectorySortState
    {
        private static string SessionKey(DirectorySortMode mode)
        {
            return "GridMove.DirectoryOrder." + mode;
        }

        internal static DataTable Load(ISession session, DirectorySortMode mode)
        {
            var original = DataSourceUtil.GetTreeDataTable();
            string saved = session.GetString(SessionKey(mode));
            if (saved != null && TryApply(original, Parse(saved), mode, "200", -1, out var restored))
            {
                return restored;
            }
            return original;
        }

        internal static JArray Parse(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }
            try
            {
                return JArray.Parse(json);
            }
            catch (JsonException)
            {
                return null;
            }
        }

        internal static bool TrySave(ISession session, DirectorySortMode mode, JArray rows)
        {
            // 以上次保存的目录为准。例如 menu.xml 上次已移出 common，再提交时不能借用它最初的父节点移回。
            var previous = Load(session, mode);
            if (!TryApply(previous, rows, mode, "200", -1, out _))
            {
                return false;
            }

            string json = rows.ToString(Formatting.None);
            session.SetString(SessionKey(mode), json);
            return true;
        }

        internal static bool TryApply(DataTable previous, JArray rows, DirectorySortMode mode,
            string protectedFolderId, object rootParent, out DataTable sorted)
        {
            sorted = previous.Clone();
            if (rows == null || rows.Count != previous.Rows.Count)
            {
                return false;
            }

            var source = previous.Rows.Cast<DataRow>().ToDictionary(row => row["Id"].ToString());
            var seen = new HashSet<string>();
            var folderPath = new List<string>();
            foreach (var token in rows)
            {
                var item = token as JObject;
                var parentToken = item?["parentId"];
                if (item == null || item.Count != 2 || item["id"]?.Type != JTokenType.String
                    || parentToken == null || (parentToken.Type != JTokenType.String && parentToken.Type != JTokenType.Null))
                {
                    return false;
                }
                string id = (string)item["id"];
                string parentId = (string)parentToken;
                if (!source.TryGetValue(id, out var original) || seen.Contains(id))
                {
                    return false;
                }

                // 快照按树的显示顺序提交：开始下一根目录后，上一根下的文件不能在后面再次出现。
                // 当前路径仅包含已出现的文件夹，同时排除了未知父节点、文件接收子项和父子循环。
                object parentKey = rootParent;
                if (parentId == null)
                {
                    folderPath.Clear();
                }
                else
                {
                    int level = folderPath.IndexOf(parentId);
                    if (level < 0)
                    {
                        return false;
                    }
                    folderPath.RemoveRange(level + 1, folderPath.Count - level - 1);
                    parentKey = source[parentId]["Id"];
                }
                if ((string)original["Type"] == "文件夹")
                {
                    folderPath.Add(id);
                }

                bool changedParent = original["ParentId"].ToString() != parentKey.ToString();
                if (changedParent && (mode == DirectorySortMode.SameParent
                    || (mode == DirectorySortMode.ProtectCommon && parentId == protectedFolderId)))
                {
                    return false;
                }

                seen.Add(id);
                var values = original.ItemArray;
                values[sorted.Columns["ParentId"].Ordinal] = parentKey;
                sorted.Rows.Add(values);
            }
            return true;
        }
    }
}
