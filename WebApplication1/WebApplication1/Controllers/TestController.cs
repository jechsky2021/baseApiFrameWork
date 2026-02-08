using Microsoft.AspNetCore.Mvc;
using DTO;
using DTO.DTOModule;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class TestController : BaseController
    {
        //https://localhost:7232/api/test/Getfun/c
        [HttpGet("{nameparams}")]
        public IActionResult Getfun(string nameparams)
        {
            DataResult ds = moduleBaseService.GetByparams( new DTO_Names() { nameparams = nameparams });
            return Ok(ds);
        }

    }
}
