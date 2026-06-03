using _1_API_Basics.Dto;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace _1_API_Basics.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        // packages to install 
        // Microsoft.AspNetCore.Authentication.JwtBearer

        UserManager<IdentityUser> userManager;
        IConfiguration configuration; // to use appsettings.json
        public AccountController(UserManager<IdentityUser> _userManager, IConfiguration _configuration)
        {
            userManager = _userManager;
            configuration = _configuration;
        }
        [HttpPost("register")] ////   http://localhost:5186/api/Account/register

        public async Task<IActionResult> Regiteration(RegisterDto userDto)
        {
            if (ModelState.IsValid)
            {
                IdentityUser user = new IdentityUser() { UserName = userDto.UserName, Email = userDto.Email };
                IdentityResult result = await userManager.CreateAsync(user, userDto.Password);
                if(result.Succeeded)
                {
                    return Ok("Account created");
                }
                return BadRequest(result.Errors);
            }
            return BadRequest(ModelState);
        }
        [HttpPost("login")] ////    /api/account/login
        public async Task<IActionResult> Login(LoginDto myDto)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByNameAsync(myDto.UserName);
                if(user != null) // UserName exists
                {
                    bool passwordMatched = await userManager.CheckPasswordAsync(user, myDto.Password);
                    if (passwordMatched) // valid user
                    {
                        #region claims

                        // Token Claims
                        List<Claim> myClaims = new List<Claim>();
                        myClaims.Add(new Claim(ClaimTypes.Name, user.UserName));
                        myClaims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
                        //myClaims.Add(new Claim(ClaimTypes.MobilePhone, "01093247acl117902123"));
                        myClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())); // id for the token

                        // adding roles to claims
                        var roles = await userManager.GetRolesAsync(user);
                        foreach(var role in roles)
                        {
                            myClaims.Add(new Claim(ClaimTypes.Role, role));
                        }

                        #endregion

                        // creating secret key + signing credentials
                        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Secret"])); // takes the key (from appsetting.json) as array of bytes (encoding)

                        // creating token signature (secret key + algorithm)
                        SigningCredentials credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

                        // creating token
                        JwtSecurityToken myToken = new JwtSecurityToken(

                            // Payload ==> claims, expire date
                            claims: myClaims,
                            expires: DateTime.Now.AddHours(1), // .AddDays(1)

                            // Signature ==> secret code "hashing"
                            signingCredentials: credentials,

                            issuer: configuration["JWT:Issuer"],   // provider url (web api) (from appsetting.json)
                            audience: configuration["JWT:Audience"] // consumer url (angular) 
                        );

                        return Ok(new
                        {
                            token = new JwtSecurityTokenHandler().WriteToken(myToken),
                            expiration = myToken.ValidTo // (1 hour in our case)
                        });
                    }
                    //return Unauthorized();
                }
                return Unauthorized();
            }
            return Unauthorized();
        }
        [HttpPost("login")] ////    /api/account/login
        public async Task<IActionResult> LoginShothand(LoginDto myDto)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByNameAsync(myDto.UserName);
                if (user != null) // UserName exists
                {
                    bool passwordMatched = await userManager.CheckPasswordAsync(user, myDto.Password);
                    if (passwordMatched) // valid user
                    {
                        // Claims
                        List<Claim> myClaims = new List<Claim>();
                        myClaims.Add(new Claim(ClaimTypes.Name, user.UserName));
                        myClaims.Add(new Claim(ClaimTypes.MobilePhone, "01093247acl117902123"));

                        // creating secret key + signing credentials
                        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Secret"])); // takes the key (from appsetting.json) as array of bytes (encoding)

                        // creating token signature (secret key + algorithm)
                        SigningCredentials credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

                        // creating token
                        JwtSecurityToken myToken = new JwtSecurityToken(
                            // Payload ==> claims, expire date
                            claims: myClaims,
                            expires: DateTime.Now.AddHours(1), // .AddDays(1)
                            // Signature ==> secret code "hashing"
                            signingCredentials: credentials
                        );

                        var tokenObject = new JwtSecurityTokenHandler().WriteToken(myToken);
                        return Ok(tokenObject);
                    }
                    //return Unauthorized();
                }
                return Unauthorized();
            }
            return Unauthorized();
        }
    }
}
