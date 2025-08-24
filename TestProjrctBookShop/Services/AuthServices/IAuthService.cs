using TestProjrctBookShop.FolderDto.AuthDto;
using TestProjrctBookShop.Helpers;

namespace TestProjrctBookShop.Services.AuthServices
{
    public interface IAuthService
    {
        Task<ResultProcessing<AuthModelDTO>> RegisterAsync(CreateNewUserDTO model);

         Task<ResultProcessing<AuthModelDTO>> CreateNewTokenAsync(CreateNewTokenDTO model);


    }
}
