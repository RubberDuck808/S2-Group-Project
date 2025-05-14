// In ViewModels folder (e.g., UserManagementViewModels.cs or a new EditUserViewModel.cs)
// using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;

public class EditUserViewModel
{
    [Required]
    public int Id { get; set; } // Hidden field in the form

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; }

    // Password fields are optional for edit. Only fill if changing.
    [StringLength(100, MinimumLength = 6, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.")]
    [DataType(DataType.Password)]
    [Display(Name = "New Password (leave blank to keep current)")]
    public string? NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Confirm New Password")]
    [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
    public string? ConfirmNewPassword { get; set; }

    [Required(ErrorMessage = "Please select a role.")]
    public string Role { get; set; } // "Admin", "Chef", or "User"
}