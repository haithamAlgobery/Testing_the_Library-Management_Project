using TestProjrctBookShop.FolderDto;
using TestProjrctBookShop.Helpers;

namespace TestProjrctBookShop.Services.BookService
{
    public interface IBookService
    {
        Task<ResultProcessing<GetDataBookDTO>> ProcessingCreateNewBookAsync(ModelCreateNewBookDTO model);
        Task<IEnumerable<GetDataBookDTO>> GetAllDataBookAsync();
    }
}
