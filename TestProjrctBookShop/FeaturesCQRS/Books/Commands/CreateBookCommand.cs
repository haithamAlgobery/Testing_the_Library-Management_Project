using MediatR;
using TestProjrctBookShop.FolderDto;
using TestProjrctBookShop.Model;

namespace TestProjrctBookShop.FeaturesCQRS.Books.Commands
{
    public record CreateBookCommand(Book model): IRequest<Book>;
    
}
