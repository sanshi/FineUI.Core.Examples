# FineUI.Core.Examples

FineUI.Core.Examples 是 FineUI 官方完整示例项目。本仓库是该项目的唯一真相源，欢迎通过 Issue 和 Pull Request 参与技术讨论与改进。

<!-- fineui-community:start -->
## 加入 FineUI 社区

欢迎[加入 FineUI 社区](https://fineui.com/fans/)，一站式获取社区版、完整示例、空项目、快速入门和 AppBox 等配套资源，及时了解版本更新，交流控件用法与项目实践。**FineUI.Core、FineUI.Pro 与 FineUI.Java 社区版均可永久免费商用**，欢迎一起分享经验、讨论问题。
<!-- fineui-community:end -->

## 依赖方式

项目文件已声明从公共软件包仓库获取的 NuGet 包 `FineUI.Core`。正常联网构建时，包管理器会自动还原依赖。

## RazorForms 控件字段

本项目已在 Web 项目的 `.csproj` 中设置 `<FineUIRazorFormsGenerateDesigner>true</FineUIRazorFormsGenerateDesigner>`。还原依赖后执行 `dotnet build`，编译器会为页面模型生成控件字段，无需运行监听脚本或提交设计文件。

在 `.cshtml` 中给控件指定固定 ID，例如 `<f:Label ID="labStatus" Text="就绪" />`，在同页 `.cshtml.cs` 的 `partial` 模型类中即可使用 `labStatus.Text`。增删控件或修改 ID 后重新构建。动态创建的控件仍由业务代码管理。

此开关只对本项目生效。已有项目升级 FineUI.Core 时可继续使用原设计文件。迁移前请先备份并核对旧文件、保留手写代码、停用旧生成任务，避免同一字段重复声明。

## 原生 Excel 示例（企业版）

生成原生 Excel 工作簿需要 FineUI 企业版。项目使用社区版时，调用 Excel 导出 API 会返回 HTTP 403；可以继续运行 HTML 表格和其他社区版示例。

在“表格 → 导出 Excel → 表格导出 Excel”下载原生工作簿。基础页调用 `ExcelExporter.ExportAsync` 并指定 `ExcelEngine.MiniExcel`。需要使用 ClosedXML 时，可将引擎设为 `ExcelEngine.ClosedXml`。项目为演示两种引擎，同时引用 [MiniExcel 1.47.0](https://www.nuget.org/packages/MiniExcel/1.47.0) 和 [ClosedXML 0.105.1](https://www.nuget.org/packages/ClosedXML/0.105.1)。

业务应用只安装所选引擎的包即可。普通 FineUI.Core 页面无需引用这两个包。导出操作使用独立下载入口，应用启动时无需注册导出服务。

## 构建

安装 .NET 8 SDK 后，在仓库根目录运行：

```powershell
dotnet restore FineUI.Core.Examples.sln
dotnet build FineUI.Core.Examples.sln -c Release --no-restore
```

## 运行

在仓库根目录启动（首次会先还原 NuGet 包并编译）：

```powershell
dotnet run --project FineUI.Core.Examples/FineUI.Core.Examples.csproj
```

启动后打开 <http://localhost:5000/> —— 地址来自 `FineUI.Core.Examples/Properties/launchSettings.json` 里的 `FineUI.Core.Examples` 配置。

也可以用 Visual Studio 打开 `FineUI.Core.Examples.sln`，把启动配置切成 `IIS Express`（<http://localhost:61517/>）。

端口被占用时，改 `Properties/launchSettings.json` 里对应配置的 `applicationUrl` 即可。

**不需要授权文件**：本仓库引用的是公共 NuGet 包 `FineUI.Core`（社区版），社区版不做授权校验，克隆下来就能直接跑。

## 页面配置

全站默认值放在 `appsettings.json` 的 `FineUI` 节。每用户的主题 Cookie 由应用的 `AppPageManagerInitializer.Initialize(pm, request)` 读取；页面基类在 GET 处理器之前调用它。

RazorForms 单页的安全策略放在每轮都会执行的 Razor 页面开头或公共服务端初始化中，并在第一个控件声明前确定。回发会重跑模板，但不会重跑 `OnGet`，因此不能只在 `OnGet` 设置这些配置：

```cshtml
@{
    var pm = PageManager.Instance;
    pm.EnableWatermark = true;
    pm.WatermarkText = "I❤︎FineUI";
}
```

配置顺序是“全站默认 → 应用公共初始化 → 单页设置 → 控件声明”。布局保留 `@F.PageManager`、样式与脚本输出；依赖控件字段的首次数据绑定放在 `Page_Load` 的 `!IsPostBack` 分支。主题 Cookie 初始化只用于 GET；CSP 安全策略及当前声明需每轮从服务器取得。

## RazorForms 升级与严格 CSP

本项目默认开启严格脚本 CSP：`CspScripts`、`CspScriptsAllowSelf`、`CspScriptsAllowNonce` 为 `true`，`CspScriptsAllowUnsafeInline`、`CspScriptsAllowUnsafeEval` 为 `false`。可信 Razor 模板脚本由框架添加每请求 nonce；回发动作使用结构化命令或具名函数。Examples 中实际加载第三方 HtmlEditor 的页面通过 `ThirdPartyEditorPageBase` 使用本页例外，打开编辑窗口的外层页面保持严格策略。

RazorForms 默认使用 JSON 首屏配置和 JSON 回发，普通控件事件回发到当前完整 URL，保留原查询参数。无需添加新的架构启用属性。MVC、RazorPages 以及明确指定网址的上传、下载、自定义 JSON 入口继续使用各自的调用方式。

升级时一起更新 FineUI.Core 包、DLL 和配套客户端资源，并刷新已经打开的页面。旧页签不能继续使用原脚本响应协议；保存结果未知时先核查业务数据，再决定是否重新提交。回滚也必须同时恢复服务器和客户端资源并刷新页面。

普通策略下，原来的 `RegisterStartupScript(Window1.GetMaximizeReference())` 和字符串消息回调仍兼容。开启严格 CSP 时，这些写法须迁为控件即时辅助方法、`PageContext.Execute`、具名函数或命令回调。例如回发中可调用 `Window1.Maximize()`；消息确认后的动作可以写成：

```csharp
new Alert
{
    Message = "保存成功！",
    OkCommand = ActiveWindow.HidePostBackCommand("saved")
}.Show();
```

执行页面函数使用 `PageContext.InvokeFunction("app.afterSave", data)`，参数是 JSON 数据。不要把脚本字符串或 `Get...Reference()` 的返回值当作函数名。首屏初始化用控件声明属性或模板中的具名函数；控件即时辅助方法保留仅在回发生效的边界。

`RendererFunction="renderSalary(2)"` 这样的 JSON 工厂参数可以保留；内联函数、脚本参数、树节点 `OnClientClick`、HTML `onclick` 和 `javascript:` 网址须迁移。可信 Razor 模板内的普通脚本可以使用页面 nonce；通过 `Html.Raw` 或用户内容注入的脚本不能自动获得授权。第三方组件需要放宽策略时应说明具体原因，不能把所有页面都视为严格 CSP 示例。

**不兼容提醒**：AJAX 的 `complete`、`success` 和全局成功钩子仍接收原始响应文本，但 RazorForms 文本已是 JSON。`AuthenticationTimeout` 等通过查找 `window.location.href` 判断跳转的代码必须改为 `JSON.parse(data)` 后检查 `commands` 中的 `page.redirect`，不会提供旧脚本正文模拟。

RazorForms 每轮回发真正重跑当前 Razor（含布局与分部模板）取声明，丢弃 HTML，不执行 OnGet 或 Page_Load；随后合并当前值，再运行一次 Page_Load 和可信事件。完整控件/事件声明不在浏览器或整页 Session 中保存。业务实际修改的有限属性与浏览器当前值继续累计，空串、null、false、0、空集合不会被模板初值覆盖。

把首次数据装载从 `DataSource="@Model.GetRows()"` 移到后台：

```csharp
protected void Page_Load(object sender, EventArgs e)
{
    if (!IsPostBack)
    {
        Grid1.DataSource = GetRows();
        Grid1.DataBind();
    }
}
```

未迁移的无副作用查询通常只多执行一次；只在 OnGet 初始化的对象、一次性资源或有副作用的模板表达式可能失败，必须调整。固定选项、页面安全策略等声明每轮从服务器取得；不要覆盖原生绑定已收到的输入模型。纯动态控件的后台方法名事件只需在创建控件时登记一次。例如，首次创建按钮时绑定 `Save_Click(object sender, EventArgs e)`，以后回发由服务器恢复按钮并核验处理方法的签名。若当前业务已撤回事件，服务器会拒绝该回发。当前固定工厂不支持任意自定义派生控件，使用前须核查。

条件/循环影响匿名位置时使用稳定业务 ID。无名或重名的表格命令改变文字、参数后，须使用唯一 CommandName 或在每轮 Page_Load 重设。由数据绑定生成且没有对应模板项的富 HTML Display，以及动态 HTML 数据字段/格式化配置，每轮在服务器重设。普通策略的旧确认/网址表达式可显式放在模板或每轮后台登记，不能作为浏览器当前文字往返。

编辑器工具栏等参数使用 `OptionItem.JsonValue`：`new OptionItem { Key = "toolbar", JsonValue = new JArray { new JArray("bold", "italic") } }`，模板可写 `JsonValue="@Model.ToolbarOptions"`。布尔使用 JValue，显式 JSON null 使用 JValue.CreateNull()。原 Value/PersistOriginal 仍兼容；字符串即使长得像 JSON，也不会自动改成结构化参数。第三方编辑器自身的 CSP 要求须另外核查。

安装 Node.js 后，在仓库根目录运行 `node tools/check-razorforms-upgrade.mjs`，可定位“协议升级必须核查”“严格 CSP 时迁移”和“人工核查”三类候选；加 `--json` 输出清单。扫描只读源码，不自动重写；原生 `?handler=...` 与 DataSource 是核查项，不能批量删除。

## Core 三种模式的 JSON 与页面模式

RazorForms、MVC 和 RazorPages 共用 JSON 首屏与 UI 响应解释器。MVC/RazorPages 保留 Action、OnPost、参数绑定及 `UIHelper.Result()`，使用无状态子集，不重跑模板，也不上传 RF 控件状态和事件身份字段。请求仍使用 URL 编码表单或 multipart，不要求改成 JSON body；独立业务 JSON 使用明确的数据响应通道。

官方项目显式开启严格内容安全策略（Content Security Policy，CSP）：允许同源脚本与每请求 nonce，禁止 unsafe-inline 和 unsafe-eval。三种模式未显式配置 unsafe-eval 时都默认禁止字符串执行。RazorForms 直接调用已有控件的动作方法，原生模式继续使用 UIHelper；共同操作可调用 `PageContext.InvokeFunction` 或结构化 ClientCommand。

应用级 `EnableRazorForms` 配置保留。全局开启 RF 时，特定原生 FineUI 页面在模型类或共同基类上添加可继承的 `[NoRazorForms]`；PageManager 的旧单页模式属性及对应标签、流式设置已废弃，设置时会报告迁移错误。普通独立上传、下载或 JSON OnPost 接口不要求此标记，不带 RF 专属字段时自然进入宿主处理器。

服务器与客户端资源一起升级，已经打开的旧页签应刷新后使用。首屏不增加数字协议版本，也不发送固定模式标记或签名模式凭据。

## 许可边界

本仓库中由合肥三生石上软件有限公司拥有著作权的示例或应用项目源代码采用 [MIT 许可证](LICENSE)。FineUI 各端框架源码、二进制软件包、内嵌的 FineUI.js 运行时以及 FineUI 名称、标识和商标不属于 MIT 授权范围，仍适用各自的商业或社区版许可。具体边界见 [NOTICE.md](NOTICE.md)。

## 参与贡献

请先阅读 `CONTRIBUTING.md`。安全问题请按 `SECURITY.md` 私下报告。

## v16.1.1 旧事件兼容示例

“其他 → 旧写法兼容”包含十个页面，演示本页 Url.Handler、OnPost、Parameter、对象绑定、表格、树、选项卡和混合事件。全部启用 RazorForms，无需添加 NoRazorForms；仅 FluentLogin 保留流式声明，其余使用 TagHelper。页面源码位于 [Pages/Other/Compatibility](FineUI.Core.Examples/Pages/Other/Compatibility)。推荐直接操作后台控件实例；UIHelper 更新不保证同步服务器属性或按 RazorForms 持久属性恢复。
