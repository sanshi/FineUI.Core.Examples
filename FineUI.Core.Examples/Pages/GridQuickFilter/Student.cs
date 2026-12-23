using System.Collections.Generic;

namespace FineUI.Core.Examples.Pages.GridQuickFilter
{
    // 让内存分页和数据库分页使用同一批学生，便于比较两种过滤范围。
    public class Student
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Major { get; set; }
        public string ClassName { get; set; }

        public static List<Student> GetStudents()
        {
            return new List<Student>
            {
                new Student { Id = "S01", Name = "张萍萍", Major = "材料系", ClassName = "一班" },
                new Student { Id = "S02", Name = "刘国", Major = "数学系", ClassName = "二班" },
                new Student { Id = "S03", Name = "周安", Major = "物理系", ClassName = "一班" },
                new Student { Id = "S04", Name = "陈飞", Major = "化学系", ClassName = "一班" },
                new Student { Id = "S05", Name = "董婷婷", Major = "材料系", ClassName = "二班" },
                new Student { Id = "S06", Name = "赵晓东", Major = "化学系", ClassName = "二班" },
                new Student { Id = "S07", Name = "李明远", Major = "化学系", ClassName = "一班" },
                new Student { Id = "S08", Name = "宋颖", Major = "物理系", ClassName = "二班" },
                new Student { Id = "S09", Name = "朱锦", Major = "化学系", ClassName = "二班" }
            };
        }
    }
}
