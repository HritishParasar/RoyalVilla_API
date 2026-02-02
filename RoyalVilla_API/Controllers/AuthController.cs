using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RoyalVilla_API.Data;
using RoyalVilla_API.Model.DTO;
using RoyalVilla_API.Repository;

namespace RoyalVilla_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthServiceRepository repository;
        private readonly JWTService jWT;

        public AuthController(IAuthServiceRepository repository , JWTService jWT)
        {
            this.repository = repository;
            this.jWT = jWT;
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody]LoginUserDTO dTO)
        {
            try
            {
                var validUser = await repository.IsValidUser(dTO.Email, dTO.Password);
                if (validUser is true)
                {
                    var userRole = await repository.GetUserRole(dTO.Email);
                    var token = jWT.GenerateToken(dTO,userRole);
                    return Ok(new { Status = "Success", Token = token });
                }
                else
                {
                    return Unauthorized(new { Status = "Error", Message = "Invalid Credentials" });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Status = "Error", Message = ex.Message });

            }   
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDTO userDTO)
        {
            var isEmailExist = await repository.IsEmailExist(userDTO.Email);
            if(isEmailExist)
                return BadRequest(new { Status = "Error", Message = "Email already exists" });
            try
            {
               await repository.RegisterUser(userDTO);
                return Ok(new { Status = "Success", Message = "User registered successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new { Status = "Error", Message = ex.Message });
            }
        }
    }
}
