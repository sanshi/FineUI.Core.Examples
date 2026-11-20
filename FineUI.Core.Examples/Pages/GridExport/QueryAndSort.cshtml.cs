namespace FineUI.Core.Examples.Pages.GridExport
{
    public partial class QueryAndSortModel : ExcelExampleModel
    {
        public QueryAndSortModel() : base("QueryAndSort", "OrderNo", "CustomerName", "Amount", "Status")
        {
        }

        public override string Customer => Request.Query["customer"] == "C002" ? "C002" : "C001";

        public override string Sort => "amount";
    }
}
