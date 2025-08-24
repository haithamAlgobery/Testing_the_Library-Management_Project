using MediatR;
using Microsoft.Extensions.Caching.Memory;
using TestProjrctBookShop.FeaturesCQRS.Books.Commands;
using TestProjrctBookShop.FeaturesCQRS.Books.Queries;
using TestProjrctBookShop.FolderDto;
using TestProjrctBookShop.Helpers;
using TestProjrctBookShop.Model;

namespace TestProjrctBookShop.Services.BookService
{
    public class BookService : IBookService
    {
        private readonly IMediator _mediator;
        private readonly IMemoryCache _cache;
        public BookService(IMediator mediator, IMemoryCache cache)
        {
            _mediator = mediator;
            _cache = cache;
        }

        public async Task<IEnumerable<GetDataBookDTO>> GetAllDataBookAsync()
        {
            TimeSpan _threshold = TimeSpan.FromMinutes(1);

            if (!_cache.TryGetValue("DataBook", out IEnumerable<GetDataBookDTO>? Data))
            {

                Data = await _mediator.Send(new GetAllBooksQuery());
                _cache.Set("DataBook", Data, _threshold);

            }

            return Data!;
        }

        public async Task<ResultProcessing<GetDataBookDTO>> ProcessingCreateNewBookAsync(ModelCreateNewBookDTO model)
        {
            var result= new ResultProcessing<GetDataBookDTO>();




            Book newBook = new()
            {
                Title = model.Title,
                Author = model.Author,
                Year=model.Year,

            };


            try
            {
                await _mediator.Send(new CreateBookCommand(newBook));

                result.Data = newBook.MapDataBook();
                result.IsSccess=true;
                return result;

            }
            catch (Exception ex) { 

            result.Message = ex.Message;
            return result;
            }

          

        }
    }
}
