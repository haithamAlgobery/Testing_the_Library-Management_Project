using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestProjrctBookShop.EmailServices;
using TestProjrctBookShop.FolderDto;
using TestProjrctBookShop.FolderRoles;
using TestProjrctBookShop.Services.BookService;

namespace TestProjrctBookShop.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;
        private readonly IEmailService _emailService;

        public BookController(IBookService bookService,IEmailService emailService)
        {
            _bookService = bookService;
           _emailService = emailService;
        }



        [HttpPost]
        [Authorize(Roles = $"{RolesName.Admin},{RolesName.Moderator}")]
        public async Task<IActionResult> CreateNewBook(ModelCreateNewBookDTO model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result=await _bookService.ProcessingCreateNewBookAsync(model);

            if(!result.IsSccess)
                return BadRequest(result.Message);


            // send email
            await _emailService.SendEmailAsync("Yussef@gmail.com", "Test Project Book Shop", "hello Ms Yussef im haitham algobery");


            return Ok(result.Data);
        }

        [HttpGet]
        [Authorize(Roles = $"{RolesName.Admin},{RolesName.Moderator},{RolesName.User}")]
        public async Task<IActionResult> GetAllBooks()
        {
            return Ok(await _bookService.GetAllDataBookAsync());
        }


      
    }
}
