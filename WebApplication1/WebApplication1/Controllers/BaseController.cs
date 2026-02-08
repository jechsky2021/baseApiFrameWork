using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProfessionalLogic.Module;
using ProfessionalLogic.Users;

namespace WebApplication1.Controllers
{
    [Authorize]
    public class BaseController : Controller
    {

        /// <summary>
        /// 从当前请求的 DI 容器中解析 IUserBaseService。
        /// 延迟解析，避免在 BaseController 构造时必须显式传入参数。
        /// </summary>
        protected IModuleBaseService moduleBaseService=>
            HttpContext?.RequestServices?.GetRequiredService<IModuleBaseService>()
            ?? throw new InvalidOperationException("IModuleBaseService 未注册或 HttpContext 为 null。请在 Program.cs 中注册服务。");

        protected IUserBaseService userBaseService =>
            HttpContext?.RequestServices?.GetRequiredService<IUserBaseService>()
            ?? throw new InvalidOperationException("IUserBaseService 未注册或 HttpContext 为 null。请在 Program.cs 中注册服务。");

    }
}
