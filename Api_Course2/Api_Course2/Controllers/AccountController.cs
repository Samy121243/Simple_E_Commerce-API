using Api_Course2.Data.Models;
using Api_Course2.DTO;
using Microsoft.AspNetCore.Authentication.OAuth.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Api_Course2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {

        private readonly UserManager<AppUser> _UserManager;
        private readonly IConfiguration configuration;
        public AccountController(UserManager<AppUser> userManager,IConfiguration configuration)
        {
            _UserManager = userManager;
            this.configuration = configuration;
           
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterNewUser(RegisterDTO register)
        {
            if(ModelState.IsValid)
            {
                AppUser user = new()
                {
                    UserName = register.UserName,
                    Email = register.Email,
                };
                IdentityResult result = await  _UserManager.CreateAsync(user,register.Password);
                if (result.Succeeded)
                {
                    return Ok("Success");
                }
                else
                {
                    foreach(var item in result.Errors)
                    {
                        ModelState.AddModelError("", item.Description);
                    }

                }
            }
            return BadRequest(ModelState);
        }


        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO login)
        {
            if (ModelState.IsValid)
            {
                AppUser? appUser = await _UserManager.FindByNameAsync(login.UserName);
                if (appUser != null)
                {
                    if (await _UserManager.CheckPasswordAsync(appUser, login.Password))
                    {
                        var claims = new List<Claim>();
                        //Claims.Add(new Claim("TokenNum","75"));
                        claims.Add(new Claim(ClaimTypes.Name, appUser.UserName));
                        claims.Add(new Claim(ClaimTypes.NameIdentifier, appUser.Id));
                        claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                        var roles = await _UserManager.GetRolesAsync(appUser);
                        foreach (var role in roles)
                        {
                            claims.Add(new Claim(ClaimTypes.Role, role.ToString()));
                        }
                        //Sidning Credentails
                        var key = new  SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"]));
                        var Sc = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
                        var Token = new JwtSecurityToken(
                                claims: claims,
                                issuer: configuration["JWT:Issuer"],
                                audience: configuration["JWT:Audience"],
                                expires: DateTime.Now.AddHours(1),
                                signingCredentials:Sc
                                
                            );
                        var _token = new
                        {
                            Token = new JwtSecurityTokenHandler().WriteToken(Token),
                            expiration = Token.ValidTo,
                        };
                        return Ok(_token);
                    }
                    else
                    {
                        return Unauthorized();
                    }
                }
                else
                {
                    ModelState.AddModelError("", "UserName Is Invalid");
                }
            }
             
            return BadRequest(ModelState);
        }
    }
}
