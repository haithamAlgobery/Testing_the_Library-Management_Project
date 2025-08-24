using System.ComponentModel.DataAnnotations;

namespace TestProjrctBookShop.FolderDto.AuthDto
{
    public class CreateNewUserDTO
    {
        [Required]
        [StringLength(90)]
        public string UserName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
       
        [Required]
        [StringLength(265)]
        public string Password { get; set; }
       
    }
}
