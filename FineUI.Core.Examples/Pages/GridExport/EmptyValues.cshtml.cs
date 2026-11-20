namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class EmptyValuesModel : ExcelExampleModel
    {
        public EmptyValuesModel() : base("EmptyValues", "Amount", "CreatedAt")
        {
        }

        public override string Variant => Request.Query["variant"] == "empty" ? "empty" : string.Empty;
    }
}
