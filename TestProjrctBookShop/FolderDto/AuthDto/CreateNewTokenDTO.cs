using System.ComponentModel.DataAnnotations;

namespace TestProjrctBookShop.FolderDto.AuthDto
{
    public class CreateNewTokenDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(265)]
        public string Password { get; set; }
    }
}
