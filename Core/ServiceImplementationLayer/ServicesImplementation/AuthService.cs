using DomainLayer.Contract;
using DomainLayer.Models;
using DTOs.AuthDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using ServiceAbstractionLayer.IServicesAbstraction;
using ServiceImplementationLayer.Exceptions;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ServiceImplementationLayer.ServicesImplementation
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly IToken _token;
        private readonly SignInManager<User> _signManager;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            UserManager<User> userManager,
            RoleManager<IdentityRole<int>> roleManager,
            IToken token,
            SignInManager<User> signManager,
            ILogger<AuthService> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _token = token;
            _signManager = signManager;
            _logger = logger;
        }

        public async Task<AuthResultDTO> RegisterAsync(RegisterDTO registerDTO)
        {
            var emailExist = await _userManager.FindByEmailAsync(registerDTO.Email);
            if (emailExist != null)
                throw new FoundEmailException("The email already exists.");

            var user = new User
            {
                DisplayName = registerDTO.DisplayName,
                UserName = registerDTO.UserName,
                Email = registerDTO.Email
            };

            var result = await _userManager.CreateAsync(user, registerDTO.Password);

            if (!result.Succeeded)
            {
                _logger.LogError("Error during user registration");
                return new AuthResultDTO
                {
                    Success = false,
                    Errors = result.Errors.Select(e => e.Description)
                };
            }

            var roleName = registerDTO.Role.ToString();
            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new IdentityRole<int>(roleName));

            await _userManager.AddToRoleAsync(user, roleName);

            return new AuthResultDTO
            {
                Success = true,
                Token = await _token.CreateToken(user, _userManager),
                UserId = user.Id,
                Email = user.Email,
                UserName = user.UserName,
                Roles = new List<string> { roleName }
            };
        }

        
        public async Task<AuthResultDTO> LoginAsync(LogintDTO logintDTO)
        {
            var user = await _userManager.FindByEmailAsync(logintDTO.Email);
            if (user == null)
                throw new FoundEmailException("Email not found, please register first.");

            var result = await _signManager.CheckPasswordSignInAsync(user, logintDTO.Password, false);
            if (result.Succeeded)
            {
                var roles = await _userManager.GetRolesAsync(user);

                return new AuthResultDTO
                {
                    Success = true,
                    Token = await _token.CreateToken(user, _userManager),
                    UserId = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    Roles = roles.ToList()
                };
            }

            _logger.LogError("Invalid login attempt");
            return new AuthResultDTO
            {
                Success = false,
                Errors = new List<string> { "Invalid credentials" }
            };
        }

    }
}
