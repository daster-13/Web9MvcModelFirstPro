using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SchoolApp.DTO;
using SchoolApp.Services;
using SchoolApp.Exceptions;
using Serilog.Data;


namespace SchoolApp.Controllers
{
    public class UserController : Controller
    {
        private readonly IApplicationService _applicationService;
        private readonly ILogger<UserController> _logger;
        public UserController(IApplicationService applicationService, ILogger<UserController> logger)
        {
            _applicationService = applicationService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize]
        public IActionResult Index()
        {
            if (User.IsInRole("ADMIN"))
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (User.IsInRole("TEACHER"))
            {
                return RedirectToAction("Index", "Teacher");
            }
            else if (User.IsInRole("STUDENT"))
            {
                return RedirectToAction("Index", "Student");
            }
            else
            {
                return RedirectToAction("AccessDenied", "Home");
            }
        }

        [HttpGet]
        [AllowAnonymous]

        public IActionResult Login()
        {
            ClaimsPrincipal? principal = HttpContext.User;
            if (!principal.Identity!.IsAuthenticated)
            {
                return View();
            }
            return RedirectToAction("Index", "User");
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(UserLoginDTO credentials)
        {
            if (!ModelState.IsValid)
            {
                return View(credentials);
            }
            try
            {
                var user = await _applicationService.UserService.VerifyAndGetUserAsync(credentials);

                //if (user is null)
                //{
                //    ViewData["ValidateMessage"] = "Bad Credentials. Username or password is invalid";
                //    return View(credentials);
                //}


                //Αυτά τα claims μπαίνουν μέσα στο authentication
                var claims = new List<Claim>
                {
                   new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                   new Claim(ClaimTypes.Name, user.Username),
                   new Claim(ClaimTypes.Role, user.Role.Name)
                };

                ClaimsIdentity identity = new(claims, CookieAuthenticationDefaults.AuthenticationScheme);


                AuthenticationProperties properties = new()
                {
                    AllowRefresh = true,
                    IsPersistent = credentials.KeepLoggedIn    // ακομα κι αν κλεισει ο bowser χωρισ να κανει login να μπει
                };

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                  CookieAuthenticationDefaults.AuthenticationScheme,
                      principal,
                      properties);


                _logger.LogInformation("User{Username} logged in", principal.Identity?.Name);
                return RedirectToAction("Index", "User");

            }
            catch (EntityNotAuthorizedException ex)
            {
                _logger.LogWarning(ex, "Unthorized login attempt for username: {Username}", credentials.Username);


                ViewData["ValidateMessage"] = "Bad Credentials.Username or password is invalid";
                return View(credentials);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                ViewData["ValidateMessage"] = ex.Message;
                return View(credentials);

            }
        }

            [HttpPost]
            [ValidateAntiForgeryToken]
            [Authorize]
            public async Task<IActionResult> Logout()
            {
                var username = User.Identity!.Name;
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                _logger.LogInformation("User {Username} logged out successfully.", username);
                return RedirectToAction("Login", "User");
            }
        }
    }

