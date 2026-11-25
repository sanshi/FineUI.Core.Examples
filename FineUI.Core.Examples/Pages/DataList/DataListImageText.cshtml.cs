using System;
using System.Data;
using System.Web;

namespace FineUI.Core.Examples.Pages.DataList
{
    public partial class DataListImageTextModel : PageBase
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
                item.Display = string.Format(
                    "<span class='country-summary'><img src='{0}' alt=''><span><strong>{1}</strong><br>{2}</span></span>",
                    HttpUtility.HtmlEncode(imageUrl),
                    HttpUtility.HtmlEncode(item.Text),
                    HttpUtility.HtmlEncode(row["Desc"].ToString()));
                DataListCountries.Items.Add(item);
            }
        }
    }
}
