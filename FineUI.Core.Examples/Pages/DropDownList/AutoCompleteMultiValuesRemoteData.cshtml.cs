using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
using System.Text.Json;
using System;

namespace FineUI.Core.Examples.Pages.DropDownList
{
    // 独立 HTTP 响应入口：不渲染 FineUI 页面，也不初始化页面主题等配置。
    public class AutoCompleteMultiValuesRemoteDataModel : PageModel
    {
        private static readonly string[] LANGUAGES = new string[]
        {
            "ActionScript",
            "AppleScript",
            "Asp",
            "BASIC",
            "C",
            "C++",
            "Clojure",
            "COBOL",
            "ColdFusion",
            "Erlang",
            "Fortran",
            "Groovy",
            "Haskell",
            "Java",
            "JavaScript",
            "Lisp",
            "Perl",
            "PHP",
            "Python",
            "Ruby",
            "Scala",
            "Scheme"
        };

        public IActionResult OnGet(string query, string selectedValues)
        {
            // 按编号回显时直接匹配已选语言；普通输入按名称包含的文字查找。
            var matches = LANGUAGES.AsEnumerable();
            if (selectedValues != null)
            {
                var selected = JsonSerializer.Deserialize<string[]>(selectedValues) ?? Array.Empty<string>();
                matches = matches.Where(language => selected.Contains(language));
            }
            else
            {
                matches = matches.Where(language => language.Contains(query ?? String.Empty, StringComparison.OrdinalIgnoreCase));
            }

            return new JsonResult(matches.Select(language => new { value = language, text = language }));
        }
    }
}
