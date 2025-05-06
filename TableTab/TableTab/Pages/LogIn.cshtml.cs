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
        public string ErrorMessage { get; set; } 

        public LoginModel(LoginService loginService)
        {
            _loginService = loginService ?? throw new ArgumentNullException(nameof(loginService));
        }

        
        public void OnGet(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }
            ReturnUrl = returnUrl ?? Url.Content("~/"); 
        }

      
        public IActionResult OnPost(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/ManagerMain"); 

            if (ModelState.IsValid) // Checks validation attributes on LoginDTO (Required, EmailAddress)
            {
                // Use the injected LoginService to authenticate
                Account authenticatedAccount = _loginService.AuthenticateUser(Input.Email, Input.Password);

                if (authenticatedAccount != null)
                {
                    // --- LOGIN SUCCESS ---
                    // !!! CRITICAL NEXT STEP: Implement persistent login !!!
                    
                    Console.WriteLine($"Login successful for {authenticatedAccount.Email}. Redirecting to {ReturnUrl}");

                    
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
    
            
            Console.WriteLine("Login attempt failed due to invalid model state.");
            return Page(); 
        }
    }
}