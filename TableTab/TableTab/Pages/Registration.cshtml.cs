using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DTO; 
using TableTab.Services; 

namespace TableTab.Pages
{
    public class RegistrationModel : PageModel
    {
        private readonly RegisterService _registerService;

        [BindProperty]
        public RegisterDTO Input { get; set; } 

        
        public RegistrationModel(RegisterService registerService)
        {
            _registerService = registerService;
        }

        public void OnGet()
        {
           
        }

        public IActionResult OnPost()
        {
            // 1. Check ASP.NET Core validation based on DTO attributes
            // 
            if (!ModelState.IsValid)
            {
                // If validation fails, return the page to display errors
                return Page();
            }

            // 2. Call the BLL (RegisterService) to handle registration logic
            bool registrationSuccess = _registerService.RegisterUser(
                Input.Username,
                Input.Email,
                Input.Password // Pass the plain password to the service
            );

            // 3. Handle the result from the BLL
            if (registrationSuccess)
            {
                
                TempData["SuccessMessage"] = "Registration successful!";

                // Redirect to ManagerMain page upon successful registration
                return RedirectToPage("/ManagerMain");
            }
            else
            {
                
                ModelState.AddModelError(string.Empty, "Registration failed. The email may already be in use, or an internal error occurred. Please try again.");
                // Return the page to show the error message
                return Page();
            }
        }
    }
}