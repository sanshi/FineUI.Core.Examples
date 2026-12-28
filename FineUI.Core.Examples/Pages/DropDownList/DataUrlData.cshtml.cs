using System;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FineUI.Core.Examples.Code;

namespace FineUI.Core.Examples.Pages.DropDownList
{
    // 该入口只返回客户 JSON，页面选择事件继续走自己的回发入口。
    public class DataUrlDataModel : PageModel
    {
        public Task<IActionResult> OnGet(string query, int? pageIndex, int? pageSize, string selectedValues, bool basic = false,
            string source = null, string region = null, string scenario = null, string caseId = null)
        {
            return ReadData(query, pageIndex, pageSize, selectedValues, basic, source, region, scenario, caseId);
        }

        public Task<IActionResult> OnPost(string query, int? pageIndex, int? pageSize, string selectedValues, bool basic = false,
            string source = null, string region = null, string scenario = null, string caseId = null)
        {
            return ReadData(query, pageIndex, pageSize, selectedValues, basic, source, region, scenario, caseId);
        }

        private async Task<IActionResult> ReadData(string query, int? pageIndex, int? pageSize, string selectedValues, bool basic = false,
            string source = null, string region = null, string scenario = null, string caseId = null)
        {
            if (scenario == "slow")
            {
                await Task.Delay(800);
            }
            if (scenario == "empty")
            {
                return new JsonResult(new { recordCount = 0, data = new object[0] });
            }
            if (scenario == "retry")
            {
                Guid parsed;
                if (!Guid.TryParseExact(caseId, "N", out parsed))
                {
                    return BadRequest("演示编号无效。");
                }
                string cookiePrefix = "fineui-dropdown-retry-";
                string cookieName = cookiePrefix + caseId;
                if (Request.Cookies[cookieName] != "1")
                {
                    // 每个演示编号使用独立标记，两个页签先后失败后仍可分别重试。
                    // 创建前清理旧标记，顺序操作最多保留八组，五分钟后由浏览器过期。
                    string cookiePath = (Request.PathBase + Request.Path).Value;
                    var previous = Request.Cookies.Keys.Where(name => name.StartsWith(cookiePrefix, StringComparison.Ordinal)
                        && name.Length == cookiePrefix.Length + 32).ToList();
                    for (int index = 0; index < previous.Count - 7; index++)
                    {
                        Response.Cookies.Delete(previous[index], new CookieOptions { Path = cookiePath });
                    }
                    // 子路径部署时包含应用前缀，例如 /examples/DropDownList/DataUrlData。
                    Response.Cookies.Append(cookieName, "1", new CookieOptions
                    {
                        HttpOnly = true, SameSite = SameSiteMode.Lax, Path = cookiePath,
                        MaxAge = TimeSpan.FromMinutes(5)
                    });
                    return StatusCode(503, "模拟首次请求失败，请重试。");
                }
            }
            try
            {
                var result = DataUrlCustomers.Query(
                    query, pageIndex, pageSize, selectedValues, basic, source, region);

                // 查询结果已经是 JSON 节点，直接输出，保留下拉列表按 Id、Name 读取的字段名。
                return Content(
                    result.ToString(Newtonsoft.Json.Formatting.None),
                    "application/json; charset=utf-8");
            }
            catch (Exception exception) when (exception is ArgumentException || exception is Newtonsoft.Json.JsonException)
            {
                return BadRequest("客户查询参数不正确。");
            }
        }
    }
}
