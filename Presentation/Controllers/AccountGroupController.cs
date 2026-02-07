using Microsoft.AspNetCore.Mvc;

namespace ACT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountGroupController : ControllerBase  // ← تغییر به ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            // اینجا منطق کسب‌وکار را می‌نویسید
            return Ok(new { Message = "Account Groups API is working!" });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(new { Id = id, Name = "Test Group" });
        }
    }
}