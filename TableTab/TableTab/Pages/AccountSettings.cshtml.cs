using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using TableTab.Helpers;
using TableTab.Models;
using Interfaces;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace TableTab.Pages
{
    public class AccountSettingsModel : PageModel
    {
        private readonly IAccountService _accountService;

        public AccountSettingsModel(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string SuccessMessage { get; set; }

        public class InputModel
        {
            [Required]
            public string Name { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [DataType(DataType.Password)]
            public string NewPassword { get; set; }

            [DataType(DataType.Password)]
            [Compare("NewPassword", ErrorMessage = "Passwords do not match.")]
            public string ConfirmPassword { get; set; }
        }

        public IActionResult OnGet()
        {
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", "User not logged in.");
                return Page();
            }

            var account = _accountService.GetAccountByEmail(email);
            if (account != null)
            {
                Input = new InputModel
                {
                    Name = account.Name,
                    Email = account.Email
                };
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var currentEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrWhiteSpace(currentEmail))
            {
                ModelState.AddModelError("", "You are not logged in.");
                return Page();
            }

            var account = _accountService.GetAccountByEmail(currentEmail);
            if (account == null)
            {
                ModelState.AddModelError("", "User not found.");
                return Page();
            }

            bool profileUpdated = _accountService.UpdateUserProfile(account.Id, Input.Name, Input.Email);

            bool passwordUpdated = true;
            if (!string.IsNullOrWhiteSpace(Input.NewPassword))
            {
                passwordUpdated = await _accountService.UpdatePasswordAsync(account.Id, Input.NewPassword);
            }

            if (profileUpdated && passwordUpdated)
            {
                if (!string.Equals(Input.Email, account.Email, StringComparison.OrdinalIgnoreCase))
                {
                    // Email was changed – force sign out to avoid stale session
                    await HttpContext.SignOutAsync();
                    TempData["SuccessMessage"] = "Email changed. Please log in again.";
                    return RedirectToPage("/Login");
                }

                SuccessMessage = "Account updated successfully.";
            }
            else
            {
                ModelState.AddModelError("", "Update failed.");
            }

            return Page();
        }
    }
}
