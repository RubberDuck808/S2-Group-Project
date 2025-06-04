using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TableTab.Services;        // For UserService
using Models.UserViewModel;     // For AddUserViewModel, EditUserViewModel, UserViewModel
using System.Collections.Generic;
using System.Linq;              // For SelectMany
using System.Security.Claims;   // For ClaimTypes (optional, for preventing self-delete)
using System.Threading.Tasks;
using System;                   // For ArgumentNullException (if you add logging)
// using Microsoft.Extensions.Logging; // Optional: for logging

namespace TableTab.Pages
{
    [Authorize(Roles = "Admin")] // Only Admins can access this page
    public class UserManagementModel : PageModel
    {
        private readonly UserService _userService;

        public List<UserViewModel> Users { get; set; }

        [BindProperty]
        public AddUserViewModel AddUserModel { get; set; }

        [BindProperty]
        public EditUserViewModel EditUserModel { get; set; }

        // Property to bind the User ID for deletion from the form
        // The name must match the 'name' attribute of the hidden input in the delete form
        [BindProperty]
        public int UserIdToDelete { get; set; }


        public UserManagementModel(UserService userService)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));

            Users = new List<UserViewModel>();
            AddUserModel = new AddUserViewModel();
            EditUserModel = new EditUserViewModel(); // Initialize
        }

        public async Task OnGetAsync(string searchTerm)
        {
            var allUsers = await _userService.GetAllUsersAsync();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLowerInvariant();
                Users = allUsers.Where(u =>
                    (u.Name != null && u.Name.ToLower().Contains(searchTerm)) ||
                    (u.Email != null && u.Email.ToLower().Contains(searchTerm)) ||
                    (u.Role != null && u.Role.ToLower().Contains(searchTerm))
                ).ToList();
            }
            else
            {
                Users = allUsers;
            }
        }

        // Handler to get user details for the Edit modal (called via AJAX)
        public async Task<IActionResult> OnGetUserDetailsAsync(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid user ID.");
            }

            var userToEdit = await _userService.GetUserByIdForEditAsync(id);
            if (userToEdit == null)
            {
                return NotFound(); // Returns a 404
            }
            return new JsonResult(userToEdit); // Return data as JSON
        }

        public async Task<IActionResult> OnPostAddUserAsync()
        {
            
                Users = await _userService.GetAllUsersAsync(); // Repopulate list if returning page with errors


            var result = await _userService.AddUserAsync(AddUserModel);

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.ErrorMessage ?? "User added successfully.";
                return RedirectToPage(); // Reload the page to see the new user
            }
            else
            {
                ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "An unexpected error occurred while adding the user.");
                Users = await _userService.GetAllUsersAsync(); // Repopulate user list
                return Page(); // Return to page, errors shown in modal (requires modal to be re-opened or handled with JS)
            }
        }

        public async Task<IActionResult> OnPostEditUserAsync()
        {
            
                Users = await _userService.GetAllUsersAsync(); // Repopulate list
                 
            

            var result = await _userService.UpdateUserAsync(EditUserModel);

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.ErrorMessage ?? "User updated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage ?? "An unexpected error occurred while updating the user.";
            }
            return RedirectToPage(); // Reload the page to see changes
        }

        // Parameter name "userIdToDelete" must match the 'name' attribute of the input field in the delete form
        public async Task<IActionResult> OnPostDeleteUserAsync() // Changed to take no direct parameter, will use [BindProperty] UserIdToDelete
        {
            if (UserIdToDelete <= 0)
            {
                TempData["ErrorMessage"] = "Invalid User ID provided for deletion.";
                return RedirectToPage();
            }

            // Optional: Prevent an admin from deleting their own account
            var currentLoggedInUserId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Gets ID of current logged-in user
            if (!string.IsNullOrEmpty(currentLoggedInUserId) && int.TryParse(currentLoggedInUserId, out int adminId))
            {
                if (adminId == UserIdToDelete)
                {
                    TempData["ErrorMessage"] = "You cannot delete your own administrator account.";
                    return RedirectToPage();
                }
            }

            var result = await _userService.DeleteUserAsync(UserIdToDelete);

            if (result.Success)
            {
                TempData["SuccessMessage"] = result.ErrorMessage ?? "User deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = result.ErrorMessage ?? "An unexpected error occurred while deleting the user.";
            }
            return RedirectToPage(); // Reload the page
        }
    }
}