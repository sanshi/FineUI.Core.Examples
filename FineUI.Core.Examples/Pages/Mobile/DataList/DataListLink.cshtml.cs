using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.Pages.Mobile.DataList
{
    public partial class DataListLinkModel : MobilePageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }


        

        private void LoadData()
        {
            DataList1.Items.Clear();
            DataTable source = DataSourceUtil.GetCountryTable();

            foreach (DataRow row in source.Rows)
            {
                DataListItem listItem = new DataListItem();
                listItem.Value = row["Id"].ToString();
                listItem.Text = row["Name"].ToString();
                string imageUrl = Url.Content("~/res/icon/flag_" + row["Image"] + ".png");
                listItem.Display = String.Format(DATALIST_ITEM_TEMPLATE,
                    HttpUtility.HtmlEncode(imageUrl),
                    HttpUtility.HtmlEncode(listItem.Text),
                    HttpUtility.HtmlEncode(row["Desc"].ToString()));

                listItem.NavigateUrl = String.Format("http://baike.baidu.com/item/{0}", HttpUtility.UrlEncode(listItem.Text));
                listItem.Target = "_blank";
                listItem.ShowArrow = true;

                DataList1.Items.Add(listItem);
            }
        }

    }
}