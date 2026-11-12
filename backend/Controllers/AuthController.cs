using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LearningCRM.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(
    UserManager<IdentityUser> userManager,
    SignInManager<IdentityUser> signInManager,
    IWebHostEnvironment environment) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(AuthRequest request)
        {
            if(!environment.IsDevelopment())
            {
                return NotFound();
            }

            var email = request.Email.Trim();

            var user = new IdentityUser
            {
                UserName = email ,
                Email = email
            };

            var result = await userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded) {
                return BadRequest(new { message = "ساخت حساب ناموفق بود." , 
                    reasons = result.Errors.Select(error => error.Description)
                });
            }

            return StatusCode(201, new { user.Id, user.Email });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(AuthRequest request)
        {
            var result = await signInManager.PasswordSignInAsync(request.Email.Trim(), 
                request.Password,
                isPersistent:false,
                lockoutOnFailure: true);

            if (!result.Succeeded) 
            {
                return Unauthorized(new {message = "ورود ناموفق بود. ایمیل و رمز عبور را بررسی کنید." });
            }

            return Ok(new { message = "ورود موفق بود."});
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me () {
            var user = await userManager.GetUserAsync(User);
            
            if (user == null) {
                return Unauthorized();
            }

            return Ok(new
            {
                user.Id,
                user.Email,
                isAdmin = User.IsInRole("Admin")
            });
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return NoContent();
        }
        public class AuthRequest
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }  = string.Empty;

            [Required]
            public string Password { get; set; } = string.Empty;    
        }

    }
}
