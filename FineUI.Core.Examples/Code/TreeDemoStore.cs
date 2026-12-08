using System;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;

namespace FineUI.Core.Examples
{
    // 一份会话可以开多个标签；ASP.NET Core 的 Session 允许这些请求并行。
    // 本地示例按会话和专题暂存七个节点，同一棵树在锁内比较版本并写入。
    internal static class TreeDemoStore
    {
        private static readonly MemoryCache States = new MemoryCache(new MemoryCacheOptions());
        private static readonly object CreationLock = new object();

        private sealed class SavedTree
        {
            public JObject State;
            public JObject LastChanges;
        }

        private static SavedTree ForSession(ISession session, string topic, bool moving)
        {
            // 先建立会话 Cookie，使用户从首次打开页面起就能在第二个标签页读取同一份数据。
            if (!session.TryGetValue("TreeDemo.Visited", out _))
            {
                session.SetString("TreeDemo.Visited", "1");
            }
            var key = (session.Id, topic);
            lock (CreationLock)
            {
                if (!States.TryGetValue(key, out SavedTree tree))
                {
                    tree = new SavedTree { State = TreeDemoState.Initial(moving) };
                    States.Set(key, tree, new MemoryCacheEntryOptions
                    {
                        SlidingExpiration = TimeSpan.FromMinutes(20)
                    });
                }
                return tree;
            }
        }

        public static JObject Read(ISession session, string topic, bool moving)
        {
            var tree = ForSession(session, topic, moving);
            lock (tree)
            {
                // 保存时替换整个对象；已拿到的快照可在锁外序列化。
                return tree.State;
            }
        }

        public static JObject Save(ISession session, string topic, bool moving, JObject changes, int version)
        {
            var tree = ForSession(session, topic, moving);
            lock (tree)
            {
                int currentVersion = (int)tree.State["version"];
                if (version != currentVersion)
                {
                    // 网络断开后可重试刚刚成功的同一份修改。另一标签已再次保存时，要求刷新。
                    bool sameSubmission = currentVersion > 0 && version == currentVersion - 1
                        && changes != null && JToken.DeepEquals(changes, tree.LastChanges);
                    return sameSubmission ? tree.State : null;
                }

                var next = TreeDemoState.Apply(tree.State, changes, version, moving);
                if (next != null && (int)next["version"] != currentVersion)
                {
                    tree.State = next;
                    tree.LastChanges = (JObject)changes.DeepClone();
                }
                return next;
            }
        }
    }
}
