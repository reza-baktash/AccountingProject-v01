using ACT.Domain.IService;
using Microsoft.AspNetCore.Mvc;

namespace ACT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class AccountGroupController(IAccountGroupService bll) : BaseController<IAccountGroupService>(bll)
    {

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(new { Message = "Account Groups API is working!" });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(new { Id = id, Name = "Test Group" });
        }
    }
}