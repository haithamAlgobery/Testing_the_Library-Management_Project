using MediatR;
using TestProjrctBookShop.DataAccess;
using TestProjrctBookShop.FeaturesCQRS.Books.Commands;
using TestProjrctBookShop.FeaturesCQRS.Books.Queries;
using TestProjrctBookShop.FolderDto;
using TestProjrctBookShop.Model;

namespace TestProjrctBookShop.FeaturesCQRS.Books.Handlers
{
    public class CreateNewBookHandler : IRequestHandler<CreateBookCommand, Book>
    {
        private AppDBContext _appDBContext;
        public CreateNewBookHandler(AppDBContext appDBContext)
        {
            _appDBContext = appDBContext;
        }

        public async Task<Book> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            await _appDBContext.Books.AddAsync(request.model);
            await _appDBContext.SaveChangesAsync();

            return await Task.FromResult(request.model);
        }

    }
}
