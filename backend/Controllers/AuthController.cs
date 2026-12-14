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

        #region LoginDebug

        [HttpPost("login")]
        public async Task<IActionResult> Login(AuthRequest request)
        {
            var user = await userManager.FindByEmailAsync(
              request.Email.Trim()
            );

            if (user == null)
            {
                Console.WriteLine("DEBUG: User not found.");

                return Unauthorized(new
                {
                    message = "ورود ناموفق بود."
                });
            }

            var isPasswordValid = await userManager.CheckPasswordAsync(
                user, request.Password
            );

            Console.WriteLine($"DEBUG: PasswordValid = {isPasswordValid}");

            var result = await signInManager.PasswordSignInAsync(
                user,
                request.Password,
                isPersistent: false,
                lockoutOnFailure: true
            );

            Console.WriteLine($"DEBUG: Succeeded = {result.Succeeded}");
            Console.WriteLine($"DEBUG: IsLockedOut = {result.IsLockedOut}");
            Console.WriteLine($"DEBUG: IsNotAllowed = {result.IsNotAllowed}");
            Console.WriteLine($"DEBUG: RequiresTwoFactor = {result.RequiresTwoFactor}");

            if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    message = "ورود ناموفق بود."
                });
            }

            return Ok(new
            {
                message = "ورود موفق بود."
            });
        }

        #endregion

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
