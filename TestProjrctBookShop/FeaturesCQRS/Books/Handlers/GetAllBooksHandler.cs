using MediatR;
using Microsoft.EntityFrameworkCore;
using TestProjrctBookShop.DataAccess;
using TestProjrctBookShop.FeaturesCQRS.Books.Queries;
using TestProjrctBookShop.FolderDto;
using TestProjrctBookShop.Helpers;

namespace TestProjrctBookShop.FeaturesCQRS.Books.Handlers
{
    public class GetAllBooksHandler : IRequestHandler<GetAllBooksQuery, IEnumerable<GetDataBookDTO>>
    {

        private AppDBContext _appDBContext;
        public GetAllBooksHandler(AppDBContext appDBContext)
        {
            _appDBContext = appDBContext;
        }

        public async Task<IEnumerable<GetDataBookDTO>> Handle(GetAllBooksQuery request, CancellationToken cancellationToken)
        {
            return await Task.FromResult(await _appDBContext.Books.Select(b => b.MapDataBook()).ToListAsync());
        }
    }
}
