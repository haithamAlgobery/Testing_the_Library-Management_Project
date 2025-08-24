using MediatR;
using TestProjrctBookShop.FolderDto;

namespace TestProjrctBookShop.FeaturesCQRS.Books.Queries
{
    public record GetAllBooksQuery :IRequest<IEnumerable<GetDataBookDTO>>;

}
