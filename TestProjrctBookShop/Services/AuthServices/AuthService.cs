using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Runtime;
using System.Security.Claims;
using System.Text;
using TestProjrctBookShop.FolderDto.AuthDto;
using TestProjrctBookShop.FolderRoles;
using TestProjrctBookShop.Helpers;

namespace TestProjrctBookShop.Services.AuthServices
{
    public class AuthService : IAuthService
    {
        public AuthService(UserManager<IdentityUser> userManager, IOptions<JWT> jwt)
        {
            _userManager = userManager;
            _jwt = jwt.Value;
        }

        public UserManager<IdentityUser> _userManager { get; }
        public JWT _jwt { get; }




        public  async Task<ResultProcessing<AuthModelDTO>> CreateNewTokenAsync(CreateNewTokenDTO model)
        {
            var authModel = new ResultProcessing<AuthModelDTO>();

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {

                authModel.Message = "Email or password is incorrect!";
                return authModel;
            }
         
            var jwtSecurityToken = await CreateToken(user);
            var rolesList = await _userManager.GetRolesAsync(user);

            authModel.IsSccess = true;
            authModel.Data.UserName = user.UserName;
            authModel.Data.Email = user.Email;
            authModel.Message = "Sccess Login ";
            authModel.Data.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            

            return authModel;
        }

        public async Task<ResultProcessing<AuthModelDTO>> RegisterAsync(CreateNewUserDTO model)
        {
            var result = new ResultProcessing<AuthModelDTO>();

            var chackEmailAndUserName = await ChackEmailAndUserNameAlreadyRegister(model.Email, model.UserName);

            if (!chackEmailAndUserName.IsSccess)
                return chackEmailAndUserName;



            var user = new IdentityUser
            {
                UserName = model.UserName,
                Email = model.Email,
               
            };


            var resultCreate = await _userManager.CreateAsync(user, model.Password);

            if (!resultCreate.Succeeded)
            {
                var errors = string.Empty;

                foreach (var error in resultCreate.Errors)
                {
                    errors += $"{error.Description} ,";

                }
                return new ResultProcessing<AuthModelDTO> { Message = errors };

            }


            await _userManager.AddToRoleAsync(user, RolesName.User);

            var jwtSecurityToken = await CreateToken(user);

            result.Data = new AuthModelDTO
            {
                UserName = user.UserName,
                Email = user.Email,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken)
            };

            result.IsSccess=true;
            return result;           
        }

        private async Task<ResultProcessing<AuthModelDTO>> ChackEmailAndUserNameAlreadyRegister(string email, string userName)
        {
            if (await _userManager.FindByEmailAsync(email) is not null)
                return new ResultProcessing<AuthModelDTO> { Message = "Email is already register" };

            if (await _userManager.FindByNameAsync(userName) is not null)
                return new ResultProcessing<AuthModelDTO> { Message = "UserName is already register" };

            return new ResultProcessing<AuthModelDTO> { IsSccess = true };

        }
        private async Task<JwtSecurityToken> CreateToken(IdentityUser user)
        {

            var userClaims = await _userManager.GetClaimsAsync(user);
            var claims = new List<Claim>();


            claims.Add(new Claim(ClaimTypes.Name, user.UserName!));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
            claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var item in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, item.ToString()));
            }

            claims.Union(userClaims);


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));



            var token = new JwtSecurityToken
            (
                claims: claims,
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                expires: DateTime.Now.AddDays(_jwt.DurationInDays),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)

            );


            return token;
        }


    }
}
