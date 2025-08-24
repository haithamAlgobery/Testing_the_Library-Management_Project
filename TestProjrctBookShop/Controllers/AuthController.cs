using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime;
using TestProjrctBookShop.FolderDto.AuthDto;
using TestProjrctBookShop.Services.AuthServices;

namespace TestProjrctBookShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(CreateNewUserDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var reuslt = await _authService.RegisterAsync(model);

            if (!reuslt.IsSccess)
                return BadRequest(reuslt.Message);

            return Ok(reuslt.Data);
        }

        [HttpPost("CreateToken")]
        public async Task<IActionResult> CreateNewToken(CreateNewTokenDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var reuslt = await _authService.CreateNewTokenAsync(model);

            if (!reuslt.IsSccess)
                return BadRequest(reuslt.Message);

            return Ok(reuslt.Data);
        }


    }
}
