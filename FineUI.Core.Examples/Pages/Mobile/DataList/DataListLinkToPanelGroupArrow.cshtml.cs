using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FineUI.Core.Examples.Pages.Mobile.DataList
{
    public partial class DataListLinkToPanelGroupArrowModel : MobilePageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadData();
            }
        }


        
        protected static readonly string DATALIST_ITEM_TEMPLATE_CHINA = "<table class=\"item-table\"><tr><td><img class=\"item-img\" src=\"{0}\"><div class=\"item-text\">{1}</div><div class=\"item-desc china\">{2}</div></td></tr></table>";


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
                string description = row["Desc"].ToString();
                string groupName = row["Group"].ToString();
                listItem.Group = groupName;

                bool opensDetails = listItem.Text != "中国";
                string template = opensDetails ? DATALIST_ITEM_TEMPLATE : DATALIST_ITEM_TEMPLATE_CHINA;
                listItem.Display = String.Format(template,
                    HttpUtility.HtmlEncode(imageUrl),
                    HttpUtility.HtmlEncode(listItem.Text),
                    HttpUtility.HtmlEncode(description));

                if (opensDetails)
                {
                    listItem.NavigateUrl = "#";
                    listItem.ShowArrow = groupName == "欧洲";
                    listItem.Attributes["imageUrl"] = imageUrl;
                    listItem.Attributes["description"] = description;
                }

                DataList1.Items.Add(listItem);
            }

        }


    }
}