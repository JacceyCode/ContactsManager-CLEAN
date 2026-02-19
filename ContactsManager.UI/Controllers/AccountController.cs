using ContactManager.Controllers;
using ContactsManager.Core.Domain.IdentityEntities;
using ContactsManager.Core.DTO;
using ContactsManager.Core.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ContactsManager.UI.Controllers
{
    [Route("[controller]/[action]")]
    //[AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<ApplicationRole> _roleManager;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<ApplicationRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        [HttpGet]
        [Authorize("NotAuthorized")]
        public async Task<IActionResult> Register()
        {
            return View();
        }

        [HttpPost]
        [Authorize("NotAuthorized")]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            // Check for validation errors
            if (ModelState.IsValid == false)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);

                return View(registerDTO);
            }

            // Registration logic will go here
            ApplicationUser newUser = new ApplicationUser()
            {
                Email = registerDTO.Email,
                UserName = registerDTO.Email,
                PhoneNumber = registerDTO.Phone,
                PersonName = registerDTO.PersonName
            };

            IdentityResult result = await _userManager.CreateAsync(newUser, registerDTO.Password);

            if (result.Succeeded == false)
            {
                foreach (IdentityError error in result.Errors)
                {
                    ModelState.AddModelError("Register", error.Description);
                }
                //ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);

                return View(registerDTO);
            }
            // Check user type
            if (registerDTO.UserType == UserTypeOptions.Admin)
            {
                // Create the Admin role if it doesn't exist
                if (_roleManager.FindByNameAsync(UserTypeOptions.Admin.ToString()) is null)
                {
                    ApplicationRole adminRole = new ApplicationRole { Name = UserTypeOptions.Admin.ToString() };
                    await _roleManager.CreateAsync(adminRole);
                }

                // Add the user to the appropriate role
                await _userManager.AddToRoleAsync(newUser, UserTypeOptions.Admin.ToString());
            }
            else
            {
                // Create the User role if it doesn't exist
                if (_roleManager.FindByNameAsync(UserTypeOptions.User.ToString()) is null)
                {
                    ApplicationRole userRole = new ApplicationRole { Name = UserTypeOptions.User.ToString() };
                    await _roleManager.CreateAsync(userRole);
                }

                // Add the user to the appropriate role
                await _userManager.AddToRoleAsync(newUser, UserTypeOptions.User.ToString());
            }

            // Sign in the user
            await _signInManager.SignInAsync(newUser, isPersistent: false);

            //return RedirectToAction("Index", "Persons");
            return RedirectToAction(nameof(PersonsController.Index), "Persons");
        }

        [HttpGet]
        [Authorize("NotAuthorized")]
        public async Task<IActionResult> Login()
        {
            return View();
        }

        [HttpPost]
        [Authorize("NotAuthorized")]
        public async Task<IActionResult> Login(LoginDTO loginDTO, string? ReturnUrl)
        {
            // Check for validation errors
            if (ModelState.IsValid == false)
            {
                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);

                return View(loginDTO);
            }

            // Sign in the user
            var result = await _signInManager.PasswordSignInAsync(loginDTO.Email!, loginDTO.Password!, isPersistent: false, lockoutOnFailure: false);


            if (result.Succeeded == false)
            {
                ModelState.AddModelError("Login", "Invalid email or password");

                return View(loginDTO);
            }

            // Check if user is admin
            ApplicationUser user = await _userManager.FindByEmailAsync(loginDTO.Email);
            if (user != null && await _userManager.IsInRoleAsync(user, UserTypeOptions.Admin.ToString()))
            {
                return RedirectToAction("Index", "Admin", new { area = "Admin"});
            }

            if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }

            //return RedirectToAction("Index", "Persons");
            return RedirectToAction(nameof(PersonsController.Index), "Persons");
        }


        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction(nameof(PersonsController.Index), "Persons");
        }

        [AllowAnonymous]
        public async Task<IActionResult> IsEmailAlreadyRegistered(string email)
        {
            ApplicationUser? user = await _userManager.FindByEmailAsync(email);
            if (user != null)
            {
                return Json(false);
            }
            else
            {
                return Json(true);
            }
        }
    }
}
