namespace FineUI.Core.Examples.Pages.Form
{
    public partial class TriggerClickModel : PageBase
    {
        protected void tbxProduct_Search_Click(object sender, TriggerClickEventArgs e)
        {
            Alert.Show("查询：" + tbxProduct.Text);
        }

        protected void tbxProduct_Details_Click(object sender, TriggerClickEventArgs e)
        {
            Alert.Show("详情：" + tbxProduct.Text);
        }
    }
}
