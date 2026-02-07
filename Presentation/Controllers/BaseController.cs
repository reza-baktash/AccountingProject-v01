using Microsoft.AspNetCore.Mvc;

namespace ACT.Api.Controllers
{
    public class BaseController<T>(T bll) : ControllerBase where T : class
    {
        protected readonly T bll = bll;
    }
}
