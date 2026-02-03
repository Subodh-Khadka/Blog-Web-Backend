using BlogWebApp.Data;
using Domain.Bislerium;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace BlogWebApp.Controllers
{
    using BlogWebApp.ViewModels;
    using Microsoft.AspNetCore.Authorization;

    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _db;
        public record LoginResponse(bool Flag, string Token, string Message);
        public record UserSession(string? Id, string? Name, string? Email, string? Role);
        public AccountController(UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager, IConfiguration configuration,
        ApplicationDbContext db,
        SignInManager<ApplicationUser> signInManager)
        {

            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _signInManager = signInManager;
            _db = db;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterVm model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // If no role is provided, assign "Blogger"
            var role = string.IsNullOrWhiteSpace(model.Role) ? "Blogger" : model.Role;

            var user = new ApplicationUser
            {
                FullName = model.FullName,
                UserName = model.Email,
                Email = model.Email
            };

            // Create user
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // If role does not exist, create it (optional but useful)
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }

            // Assign role to user
            await _userManager.AddToRoleAsync(user, role);

            return Ok("User registered successfully.");
        }


        [HttpPost("Login")]
        public async Task<LoginResponse> Login([FromBody] LoginVm loginUser)
        {
            var result = await _signInManager.PasswordSignInAsync(loginUser.Email,
                loginUser.Password, false, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                return new LoginResponse(false, null!, "Login not completed");
            }

            // Find user
            var getUser = await _userManager.FindByEmailAsync(loginUser.Email);

            if (getUser == null)
            {
                return new LoginResponse(false, null!, "User not found");
            }

            var getUserRole = await _userManager.GetRolesAsync(getUser);
            var userSession = new UserSession(getUser.Id, getUser.UserName,
                getUser.Email, getUserRole.FirstOrDefault() ?? "User");

            string token = GenerateToken(userSession);
            return new LoginResponse(true, token!, "Login completed");
        }


        private string GenerateToken(UserSession user)
        {
            var securityKey = new
            SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey,
            SecurityAlgorithms.HmacSha256);
            var userClaims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
                };

            var durationInMinutes = int.Parse(_configuration["Jwt:DurationInMinutes"]);

            var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: userClaims,
            expires: DateTime.Now.AddMinutes(durationInMinutes),
            signingCredentials: credentials

            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpGet("UserProfile/{userId}")]
        //[Authorize]
        public async Task<ActionResult<UserProfileVm>> UserProfile(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null || user.IsDeleted)
                return NotFound();

            // Create a user profile view model based on the user information
            var userProfile = new UserProfileVm
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Bio = user.Bio,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                ProfilePictureUrl = user.ProfilePictureUrl,
            };

            return userProfile;
        }

        [HttpPost("UpdateUser/{userId}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> EditUserProfile(string userId, UserProfileVm updatedProfile, IFormFile profilePicture)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null || user.IsDeleted)
                    return NotFound();

                // AccountController.cs - EditUserProfile
                user.FullName = updatedProfile.FullName;
                user.Email = updatedProfile.Email;
                user.UserName = updatedProfile.Email; 
                user.DateOfBirth = updatedProfile.DateOfBirth;
                user.Address = updatedProfile.Address;
                user.Bio = updatedProfile.Bio;


                if (profilePicture != null && profilePicture.Length > 0)
                {
                    var fileName = $"{Guid.NewGuid().ToString()}{Path.GetExtension(profilePicture.FileName)}";
                    var filePath = Path.Combine("wwwroot", "Images", "ProfilePictures", fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await profilePicture.CopyToAsync(stream);
                    }

                    user.ProfilePictureUrl = $"/Images/ProfilePictures/{fileName}";
                }

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    return Ok("User updated successfully.");
                }
                else
                {
                    return BadRequest(result.Errors);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred while updating user: {ex.Message}");
            }
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetCurrentUser()
        {
            var email = User?.FindFirstValue(ClaimTypes.Email);
            if (email == null)
                return Unauthorized();

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || user.IsDeleted)
                return NotFound();

            // Fetch role from Identity
            var roles = await _userManager.GetRolesAsync(user);
            var role = roles.FirstOrDefault() ?? "User";

            return Ok(new
            {
                user.Id,
                user.Email,
                user.FullName,
                user.Address,
                user.ProfilePictureUrl,
                user.Bio,
                user.DateOfBirth,
                Role = role
            });
        }

        [Authorize]
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordVm model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null) return NotFound();

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new { message = "Password changed successfully." });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("ChangeUserPassword/{userId}")]
        public async Task<IActionResult> ChangeUserPasswordByAdmin(string userId, [FromBody] ChangePasswodByAdminVm model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Find the user
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound("User not found.");

            // Remove the current password (if exists) and set new password
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return BadRequest(errors);
            }

            return Ok("Password changed successfully.");
        }

    }

}
