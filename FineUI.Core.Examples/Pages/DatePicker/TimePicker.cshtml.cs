using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace FineUI.Core.Examples.Pages.DatePicker
{
    public partial class TimePickerModel : PageBase
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            var result = String.Format("日期：{0}  时间：{1}",
                DatePicker1.Text,
                TimePicker1.Text);

            labResult.Text = result;
        }

        protected void btnToggleHours_Click(object sender, EventArgs e)
        {
            // 日期选择器独立保存用户选择。时间列表只取边界的时和分，清空后重新使用标签里的备用文本。
            if (!TimePicker1.MinTime.HasValue)
            {
                var today = DateTime.Today;
                TimePicker1.MinTime = today.AddHours(9).AddMinutes(30);
                TimePicker1.MaxTime = today.AddHours(11).AddMinutes(30);
            }
            else
            {
                TimePicker1.MinTime = null;
                TimePicker1.MaxTime = null;
            }
        }
    }
}
