using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using FinancesApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace FinancesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public partial class AccountController : ControllerBase
    {
        private readonly UserManager<AplicationUser> _userManager;
        private readonly RoleManager<Roles> _roleManager;
        private readonly SignInManager<AplicationUser> _signInManager;
        private readonly IConfiguration _configuration;



        public AccountController
        (
            UserManager<AplicationUser> userManager,
            SignInManager<AplicationUser> signInManager,
            IConfiguration configuration,
            RoleManager<Roles> roleManager
        )
        {
            _userManager = userManager;
            _signInManager = signInManager;
            this._configuration = configuration;
            this._roleManager = roleManager;
        }

        //verificar que usuario esta activo
        //public AccountController
        //(
        //    UserManager<AplicationUser> userManager,
        //    RoleManager<IdentityRole> roleManager
        //)
        //{
        //    this._userManager = userManager;
        //    this._roleManager = roleManager;
        //}

        [Route("Create")]
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserInfo model)
        {
            if (ModelState.IsValid)
            {
                var user = new AplicationUser { UserName = model.Email, Email = model.Email };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    
                    return BuildToken(model);

                }
                else
                {
                    return BadRequest("Username or password invalid");
                }
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpGet]
        [Route("users")]
        public IQueryable Users()
        {
            if (ModelState.IsValid)
            {
                var result = _userManager.Users;
                return result;
            }
            else
            {
                return null;
            }
        }

        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] UserInfo userInfo)
        {
            try
            {


                if (ModelState.IsValid)
                {
                    var result = await _signInManager.PasswordSignInAsync(userInfo.Email, userInfo.Password, isPersistent: false, lockoutOnFailure: false);
                    if (result.Succeeded)
                    {
                        if (userInfo == null)
                        {
                            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                            return BadRequest(ModelState);
                        }

                        //if (User.Identity.IsAuthenticated) 
                        //{
                        //    var r = new Roles();
                        //    r.Name = "Accountant";
                        //    await _roleManager.CreateAsync(r);
                        //    var user = await _userManager.GetUserAsync(HttpContext.User);
                        //    await _userManager.AddToRoleAsync(user, "Accountant");

                        //}
                        //else
                        //{
                        //    return BadRequest();
                        //}
                        return BuildToken(userInfo);
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                        return BadRequest(ModelState);
                    }
                }
                else
                {
                    return BadRequest(ModelState);
                }
            }
            catch(Exception e)
            {
                return Ok(e);
            }
        }


        private IActionResult BuildToken(UserInfo userInfo)
        {
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.UniqueName, userInfo.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Role,userInfo.Rol)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Secret"]));
            //var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("hola"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var expiration = DateTime.UtcNow.AddHours(1);

            JwtSecurityToken token = new JwtSecurityToken(
               issuer: "yourdomain.com",
               audience: "yourdomain.com",
               claims,
               expires: expiration,
               signingCredentials: creds);

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = expiration,
                email = userInfo.Email
            });

        }


    }
}
