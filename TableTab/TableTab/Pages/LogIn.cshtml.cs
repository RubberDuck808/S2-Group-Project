using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DTO; // Reference your DTO project/namespace
using TableTab.Services; // Reference your BLL Service namespace
using TableTab.Models; // To use the Account model type

// *** IMPORTANT: Add Authentication using statements when setting up persistent login ***
// using Microsoft.AspNetCore.Authentication;
// using Microsoft.AspNetCore.Authentication.Cookies;
// using System.Security.Claims;
// using System.Threading.Tasks;
// using System.Collections.Generic;


namespace TableTab.Pages
{
    public class LoginModel : PageModel
    {
        private readonly LoginService _loginService;

        [BindProperty]
        public LoginDTO Input { get; set; } // Use the DTO for binding

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; } // To show general errors passed via TempData

        public LoginModel(LoginService loginService)
        {
            _loginService = loginService ?? throw new ArgumentNullException(nameof(loginService));
        }

        // Use OnGet, not OnGetAsync unless you have async operations here
        public void OnGet(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
            ReturnUrl = returnUrl ?? Url.Content("~/"); // Set default return URL
        }

        // Changed to OnPostAsync if/when HttpContext.SignInAsync is added
        public IActionResult OnPost(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/ManagerMain"); // Default redirect after successful login

            if (ModelState.IsValid) // Checks validation attributes on LoginDTO (Required, EmailAddress)
            {
                // Use the injected LoginService to authenticate
                Account authenticatedAccount = _loginService.AuthenticateUser(Input.Email, Input.Password);

                if (authenticatedAccount != null)
                {
                    // --- LOGIN SUCCESS ---
                    // !!! CRITICAL NEXT STEP: Implement persistent login !!!
                    // You MUST add code here to actually sign the user in using
                    // ASP.NET Core Identity or Cookie Authentication. Otherwise,
                    // the user will not stay logged in on subsequent requests.
                    // See previous response for commented-out cookie example.
                    Console.WriteLine($"Login successful for {authenticatedAccount.Email}. Redirecting to {ReturnUrl}");

                    // Redirect to the target page (e.g., ManagerMain or the original requested URL)
                    return LocalRedirect(ReturnUrl);
                }
                else
                {
                    // --- LOGIN FAILED ---
                    ModelState.AddModelError(string.Empty, "Invalid email or password.");
                    Console.WriteLine($"Login failed for email: {Input.Email}");
                    return Page(); // Show the login page again with the error message
                }
            }
    
            // If Input validation fails (e.g., Email format wrong)
            Console.WriteLine("Login attempt failed due to invalid model state.");
            return Page(); // Show the login page again with validation errors
        }
    }
}