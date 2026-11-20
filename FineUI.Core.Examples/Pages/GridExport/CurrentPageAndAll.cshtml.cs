namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class CurrentPageAndAllModel : ExcelExampleModel
    {
        public CurrentPageAndAllModel() : base("CurrentPageAndAll", "OrderNo", "CustomerName", "Amount", "CreatedAt")
        {
        }

        public override int PageIndex => ReadPageIndex();
    }
}
