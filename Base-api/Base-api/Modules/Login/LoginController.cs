using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Model;
using Serilog;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;

namespace js_autocast_msp_api.Modules.Login
{
    public class LoginController : Controller
    {
        private readonly IMapper _mapper;
        private ILoginService _userService;
        private readonly IConfiguration _configuration;
        public LoginController(ILoginService loginService, IMapper mapper, IConfiguration configuration)
        {
            _userService = loginService;
            _mapper = mapper;
            _configuration = configuration;
        }
        [AllowAnonymous]
        [HttpPost("Authenticate")]
        public ActionResult<UserModel> Authenticate(AuthenticateModel model)
        {
            if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.Password))
            {
                return BadRequest(new { message = "Username or Password should not be empty." });
            }
            try
            {
                System.Data.DataSet userTable = _userService.GetEmployeeDetailsByUsername(model);
                // check if username exists
                if (userTable.Tables.Count == 0)
                {
                    return BadRequest(new { message = "Invalid Employee Code" });
                }
                List<UserWithCredModel> Userlist = new List<UserWithCredModel>();
                Userlist = Common.ConvertToList<UserWithCredModel>(userTable.Tables[0]);

                // check if username exists
                if (Userlist == null || Userlist.Count == 0)
                {
                    return BadRequest(new { message = "No User With the Employee Code" });
                }
                //
                if (Userlist.Count > 1)
                {
                    return BadRequest(new { message = "Multiple Users With Same Username" });
                }

                if (Userlist != null && Userlist.Count > 0 && Userlist[0] != null)
                {
                    UserWithCredModel userwithCredentialsModel = _mapper.Map<UserWithCredModel>(Userlist[0]);
                    // check if password is correct
                    if (!Common.VerifyPasswordHash(model.Password, userwithCredentialsModel.PasswordHash, userwithCredentialsModel.PasswordSalt))
                    {
                        return BadRequest(new { message = "Incorrect Employee Code or Password" });
                    }
                    string tokenString = GenerateJwtToken(model.Username, userwithCredentialsModel.RoleName);
                    userwithCredentialsModel.Token = tokenString;
                    //UserModel userModel = _mapper.Map<UserModel>(userwithCredentialsModel);

                    return Ok(userwithCredentialsModel);
                }
                return BadRequest();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message);
                return NotFound(ex.Message);
            }
        }
        private string GenerateJwtToken(string username, string Role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, Role)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
