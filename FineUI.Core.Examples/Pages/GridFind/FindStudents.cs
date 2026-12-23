using System.Collections.Generic;
using System.Linq;

namespace FineUI.Core.Examples.Pages.GridFind
{
    internal static class FindStudents
    {
        internal sealed class Student
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string EntranceYear { get; set; }
            public string Major { get; set; }
            public string ClassName { get; set; }
            public string StudyStatus { get; set; }
        }

        // 固定学生顺序，便于核对翻到第二页后只有三处“物理”。实际业务可将查询换成数据库查询。
        internal static IEnumerable<Student> Query(string year)
        {
            var students = new[]
            {
                new Student { Id = "R1", Name = "张萍萍", EntranceYear = "2000", Major = "材料科学与工程系", ClassName = "材料一班", StudyStatus = "已毕业" },
                new Student { Id = "R2", Name = "陈飞", EntranceYear = "2000", Major = "化学系", ClassName = "理科一班", StudyStatus = "已毕业" },
                new Student { Id = "R5", Name = "康颖颖", EntranceYear = "2008", Major = "数学系", ClassName = "数学一班", StudyStatus = "已毕业" },
                new Student { Id = "R13", Name = "李明远", EntranceYear = "2012", Major = "信息管理系", ClassName = "信管一班", StudyStatus = "已毕业" },
                new Student { Id = "R14", Name = "赵晓禾", EntranceYear = "2020", Major = "数学系", ClassName = "数学二班", StudyStatus = "在读" },
                new Student { Id = "R15", Name = "周子安", EntranceYear = "2008", Major = "自动化系", ClassName = "自动化二班", StudyStatus = "已毕业" },
                new Student { Id = "R17", Name = "林嘉宁", EntranceYear = "2000", Major = "中文系", ClassName = "中文一班", StudyStatus = "已毕业" },
                new Student { Id = "R18", Name = "王清扬", EntranceYear = "2008", Major = "历史系", ClassName = "历史二班", StudyStatus = "已毕业" },
                new Student { Id = "R19", Name = "徐文静", EntranceYear = "2012", Major = "计算机系", ClassName = "计算机一班", StudyStatus = "已毕业" },
                new Student { Id = "R3", Name = "董婷婷", EntranceYear = "2000", Major = "化学系", ClassName = "理科一班", StudyStatus = "已毕业" },
                new Student { Id = "R20", Name = "朱浩然", EntranceYear = "2020", Major = "建筑系", ClassName = "建筑二班", StudyStatus = "在读" },
                new Student { Id = "R21", Name = "孙浩", EntranceYear = "2000", Major = "机械工程系", ClassName = "机械一班", StudyStatus = "已毕业" },
                new Student { Id = "R22", Name = "许若晴", EntranceYear = "2008", Major = "外语系", ClassName = "英语二班", StudyStatus = "已毕业" },
                new Student { Id = "R23", Name = "宋宇航", EntranceYear = "2012", Major = "自动化系", ClassName = "自动化一班", StudyStatus = "已毕业" },
                new Student { Id = "R24", Name = "梁欣", EntranceYear = "2020", Major = "数学系", ClassName = "数学一班", StudyStatus = "在读" },
                new Student { Id = "R4", Name = "刘国", EntranceYear = "2020", Major = "化学系", ClassName = "理科二班", StudyStatus = "在读" },
                new Student { Id = "R6", Name = "彭博", EntranceYear = "2008", Major = "数学系", ClassName = "数学一班", StudyStatus = "已毕业" },
                new Student { Id = "R8", Name = "唐超", EntranceYear = "2004", Major = "物理系", ClassName = "理学一班", StudyStatus = "已毕业" },
                new Student { Id = "R7", Name = "黄婷婷", EntranceYear = "2008", Major = "数学系", ClassName = "数学一班", StudyStatus = "已毕业" },
                new Student { Id = "R25", Name = "吴晨", EntranceYear = "2000", Major = "信息管理系", ClassName = "信管一班", StudyStatus = "已毕业" },
                new Student { Id = "R26", Name = "韩小雨", EntranceYear = "2008", Major = "中文系", ClassName = "中文二班", StudyStatus = "已毕业" },
                new Student { Id = "R27", Name = "蒋雪", EntranceYear = "2012", Major = "外语系", ClassName = "英语一班", StudyStatus = "已毕业" },
                new Student { Id = "R28", Name = "范博文", EntranceYear = "2020", Major = "计算机系", ClassName = "计算机二班", StudyStatus = "在读" },
                new Student { Id = "R29", Name = "苏悦", EntranceYear = "2000", Major = "历史系", ClassName = "历史一班", StudyStatus = "已毕业" },
                new Student { Id = "R30", Name = "叶明轩", EntranceYear = "2008", Major = "建筑系", ClassName = "建筑一班", StudyStatus = "已毕业" },
                new Student { Id = "R9", Name = "杨婷婷", EntranceYear = "2004", Major = "物理系", ClassName = "理学一班", StudyStatus = "已毕业" },
                new Student { Id = "R31", Name = "高阳", EntranceYear = "2012", Major = "机械工程系", ClassName = "机械二班", StudyStatus = "已毕业" },
                new Student { Id = "R32", Name = "罗晓月", EntranceYear = "2020", Major = "材料科学与工程系", ClassName = "材料一班", StudyStatus = "在读" },
                new Student { Id = "R11", Name = "董国", EntranceYear = "2004", Major = "自动化系", ClassName = "自动化一班", StudyStatus = "已毕业" },
                new Student { Id = "R12", Name = "张三石", EntranceYear = "2012", Major = "材料科学与工程系", ClassName = "材料二班", StudyStatus = "已毕业" },
                new Student { Id = "R10", Name = "徐鹏", EntranceYear = "2020", Major = "物理系", ClassName = "理学二班", StudyStatus = "在读" },
                new Student { Id = "R16", Name = "沈静宜", EntranceYear = "2020", Major = "信息管理系", ClassName = "信管二班", StudyStatus = "在读" },
            };
            return students.Where(student => string.IsNullOrEmpty(year) || student.EntranceYear == year);
        }
    }
}
