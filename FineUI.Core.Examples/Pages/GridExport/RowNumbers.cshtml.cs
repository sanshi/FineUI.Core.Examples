namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class RowNumbersModel : ExcelExampleModel
    {
        public RowNumbersModel() : base("RowNumbers", "Sequence", "OrderNo")
        {
        }

        public override int PageIndex => ReadPageIndex();
    }
}
