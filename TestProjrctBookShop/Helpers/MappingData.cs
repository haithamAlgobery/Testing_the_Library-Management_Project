using TestProjrctBookShop.FolderDto;
using TestProjrctBookShop.Model;

namespace TestProjrctBookShop.Helpers
{
    public static class MappingData
    {

        public static GetDataBookDTO MapDataBook(this Book entity)
        {
            return new GetDataBookDTO
            {
                Title = entity.Title,
                Author = entity.Author,
                Id = entity.Id,
                Year = entity.Year,
            };
        }


    }
}
