using System.Data;

namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class StudentGroupHeadersModel : ExcelExampleModel
    {
        public StudentGroupHeadersModel() : base("StudentGroupHeaders", "Number", "Name", "Gender", "ChineseScore", "MathScore", "TotalScore", "Major", "LogTime")
        {
        }

        public DataTable Students => DataSourceUtil.GetDataTable();
    }
}
