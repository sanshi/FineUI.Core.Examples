namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class ColumnTitlesModel : ExcelExampleModel
    {
        public ColumnTitlesModel() : base("ColumnTitles", "OrderNo", "CustomerName", "Amount", "CreatedAt")
        {
        }

        public override string Variant => Request.Query["variant"] == "tax" ? "tax" : string.Empty;
    }
}
