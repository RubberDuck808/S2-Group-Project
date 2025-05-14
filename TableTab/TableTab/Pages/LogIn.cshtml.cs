using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DTO; // Assuming LoginDTO is here
using TableTab.Services; // For LoginService
using TableTab.Models; // For Account, Admin, Chef, User classes

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Collections.Generic;
using System; // For ArgumentNullException
using System.ComponentModel.DataAnnotations; // For DisplayAttribute if used in LoginDTO

namespace TableTab.Pages
{
    public class LoginModel : PageModel
    {
        private readonly LoginService _loginService;

        [BindProperty]
        public LoginDTO Input { get; set; }

        [TempData]
        public string ErrorMessage { get; set; } // To display general errors passed via TempData

        // This property is used to redirect the user back to the page they were trying to access
        // if they were redirected to the login page.
        public string ReturnUrl { get; set; }

        public LoginModel(LoginService loginService)
        {
            _loginService = loginService ?? throw new ArgumentNullException(nameof(loginService));
            Input = new LoginDTO(); // Initialize to prevent null reference issues
        }

        public void OnGet(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
            ReturnUrl = returnUrl ?? Url.Content("~/index"); // Default to home page if no returnUrl specified
            // Optional: If a user navigates to /Login while already authenticated, redirect them.
            // if (User.Identity.IsAuthenticated)
            // {
            //     // Redirect based on role or to a default authenticated page
            //     // This logic would be similar to the post-login redirection
            // }
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/"); // Set default return URL for this post

            if (!ModelState.IsValid) // Checks validation attributes on LoginDTO (e.g., [Required], [EmailAddress])
            {
                Console.WriteLine("LoginModel: Login attempt failed due to invalid model state.");
                return Page(); // Show the login page again with validation errors
            }

            // Use the injected LoginService to authenticate
            Account authenticatedAccount = _loginService.AuthenticateUser(Input.Email, Input.Password);

            if (authenticatedAccount != null)
            {
                // --- LOGIN SUCCESS ---

                // 1. Create Claims for the authenticated user
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, authenticatedAccount.Name ?? authenticatedAccount.Email), // User's display name or email
                    new Claim(ClaimTypes.Email, authenticatedAccount.Email),
                    new Claim(ClaimTypes.Role, authenticatedAccount.Role) // The Role from your Account base class
                    // Optional: Add User ID as NameIdentifier
                    // new Claim(ClaimTypes.NameIdentifier, authenticatedAccount.Id.ToString()),
                };

                // 2. Create ClaimsIdentity (specifies authentication type)
                var claimsIdentity = new ClaimsIdentity(
                    claims, CookieAuthenticationDefaults.AuthenticationScheme);

                // 3. Define AuthenticationProperties (e.g., for "Remember Me")
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = Input.RememberMe, // Value from the "Remember me" checkbox on the form
                    // You can set other properties like IssuedUtc or ExpiresUtc if needed
                    // ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60), // Example: Cookie expires in 60 minutes
                };

                // 4. Sign in the user using ASP.NET Core's authentication system
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                Console.WriteLine($"LoginModel: Login successful for {authenticatedAccount.Email} with role {authenticatedAccount.Role}.");

                // 5. Role-based Redirection
                string redirectUrl;
                switch (authenticatedAccount.Role.ToLowerInvariant()) // Use ToLowerInvariant for case-insensitive role matching
                {
                    case "admin":
                        redirectUrl = "/ManagementStock";
                        break;
                    case "chef":
                        redirectUrl = "/Kitchen";
                        break;
                    case "user":
                        redirectUrl = "/Index"; // Or just "/" if Index is your application's root page
                        break;
                    default:
                        // Fallback for unknown roles or if Role is somehow null/empty
                        Console.WriteLine($"LoginModel: Unknown or missing role: '{authenticatedAccount.Role}'. Redirecting to default page.");
                        redirectUrl = "/Index"; // Sensible default page
                        break;
                }
                Console.WriteLine($"LoginModel: Redirecting to {redirectUrl}.");
                return LocalRedirect(redirectUrl);
            }
            else
            {
                // --- LOGIN FAILED ---
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                Console.WriteLine($"LoginModel: Login failed for email: {Input.Email}.");
                return Page(); // Show the login page again with the error message
            }
        }
    }
}