namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class DataTableModel : ExcelExampleModel
    {
        public DataTableModel() : base("DataTable", "Name", "Amount", "CreatedAt")
        {
        }

        public System.Data.DataTable Table => ExcelExportExamples.ExcelExportDemo.CreateTable(false);
    }
}
