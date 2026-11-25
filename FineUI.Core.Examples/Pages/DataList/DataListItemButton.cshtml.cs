using System;
using System.Data;

namespace FineUI.Core.Examples.Pages.DataList
{
    public partial class DataListItemButtonModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            foreach (DataRow row in DataSourceUtil.GetCountryTable().Rows)
            {
                var item = new DataListItem(row["Name"].ToString(), row["Id"].ToString());
                item.Attributes["description"] = row["Desc"].ToString();
                DataListCountries.Items.Add(item);
            }
        }
    }
}
