using System;
using System.Data;

namespace FineUI.Core.Examples.Pages.DataList
{
    public partial class DataListDetailsModel : PageBase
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
                string imageUrl = Url.Content("~/res/icon/flag_" + row["Image"] + ".png");
                item.NavigateUrl = "#";
                item.ShowArrow = true;
                item.Attributes["imageUrl"] = imageUrl;
                item.Attributes["description"] = row["Desc"].ToString();
                DataListCountries.Items.Add(item);
            }
        }
    }
}
