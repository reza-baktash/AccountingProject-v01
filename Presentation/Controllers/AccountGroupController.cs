using ACT.Domain.IService;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ACT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]

    public class AccountGroupController(IAccountGroupService bll) : BaseController<IAccountGroupService>(bll)
    {

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await bll.GetTreeAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(new { Id = id, Name = "Test Group" });
        }
    }
}