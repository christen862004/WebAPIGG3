using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAPIGG3.Dtos;
using WebAPIGG3.Models;

namespace WebAPIGG3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration config;

        public AccountController(UserManager<ApplicationUser> userManager,IConfiguration config)
        {
            this.userManager = userManager;
            this.config = config;
        }
        [HttpPost("Register")]//api/account/register
        public async Task<IActionResult> Register(RegisterUserDto userFromReq)
        {
            if(ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser() {
                UserName=userFromReq.UserName,
                    Email = userFromReq.Email,
                    PasswordHash = userFromReq.Password,

                };
                IdentityResult result= await userManager.CreateAsync(user,userFromReq.Password);
                if (result.Succeeded)
                {
                    return Ok("Account Createdd Success");
                }
                foreach (var item in result.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
            return BadRequest(ModelState);
        }

        [HttpPost("Login")]//api/account/login
        public async Task<IActionResult> Login(LoginUserDto userFromReq)
        {
            if (ModelState.IsValid) {
                //check account valiad
                ApplicationUser userFromDB = await userManager.FindByNameAsync(userFromReq.UserName);
                if (userFromDB != null)
                {
                    //check password
                    bool found=await userManager.CheckPasswordAsync(userFromDB, userFromReq.Password);
                    if (found)
                    {
                        #region SigningCrydential
                        string key = config["Jwt:Key"];
                        SymmetricSecurityKey securitKey = new (Encoding.UTF8.GetBytes(key));

                        SigningCredentials signingCredential = new SigningCredentials(securitKey, SecurityAlgorithms.HmacSha256);
                        #endregion

                        #region define token claims
                        List<Claim> tokenclaims = new List<Claim>();//id,username,roles,jit
                        tokenclaims.Add(new Claim(ClaimTypes.NameIdentifier, userFromDB.Id));
                        tokenclaims.Add(new Claim(ClaimTypes.Name, userFromDB.UserName));
                        tokenclaims.Add(new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()));//generate id to token

                        var userRoles =await  userManager.GetRolesAsync(userFromDB);
                        foreach (var role in userRoles)
                        {
                            tokenclaims.Add(new Claim(ClaimTypes.Role,role));
                        }
                        #endregion
                        //genereate token
                        JwtSecurityToken myToken = new JwtSecurityToken(
                            issuer: config["Jwt:Iss"],
                            audience: config["Jwt:Aud"],
                            claims: tokenclaims,
                            expires:DateTime.Now.AddDays(1),
                            signingCredentials: signingCredential

                            );//

                        return Ok(new
                        {
                            expired=DateTime.Now.AddDays(1),
                            token=new JwtSecurityTokenHandler().WriteToken(myToken)
                        });
                    }
                }
                ModelState.AddModelError("", "Invaliad Account");
            }
            return BadRequest(ModelState);
           //genberate token
        }
    }
}
