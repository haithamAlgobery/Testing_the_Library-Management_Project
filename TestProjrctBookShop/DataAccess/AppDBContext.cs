using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using TestProjrctBookShop.Model;
using TestProjrctBookShop.FolderRoles;
namespace TestProjrctBookShop.DataAccess
{
    public class AppDBContext : IdentityDbContext<IdentityUser>
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
            
        }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = RolesName.AdminId,
                    Name = RolesName.Admin,
                    NormalizedName = RolesName.Admin.ToUpper()
                },
                new IdentityRole
                {
                    Id = RolesName.ModeratorId,
                    Name = RolesName.Moderator,
                    NormalizedName = RolesName.Moderator.ToUpper()
                },
                new IdentityRole
                {
                    Id = RolesName.UserId,
                    Name = RolesName.User,
                    NormalizedName = RolesName.User.ToUpper()
                }
            );

        }
    }
}
