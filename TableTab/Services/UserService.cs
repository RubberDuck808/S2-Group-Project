
using Models.UserViewModel;
using TableTab.AccountQuery;
using TableTab.Helpers;
using TableTab.Models;

public class UserService
{
    private readonly AccountQueryDB _accountQueryDb;

    public UserService(AccountQueryDB accountQueryDb)
    {
        _accountQueryDb = accountQueryDb;
    }
    public async Task<EditUserViewModel?> GetUserByIdForEditAsync(int userId)
    {
        var account = await _accountQueryDb.GetAccountByIdAsync(userId); // You'll need this in DAL
        if (account == null) return null;

        return new EditUserViewModel
        {
            Id = account.Id,
            Name = account.Name,
            Email = account.Email,
            Role = account.Role
            // Password fields are not populated for edit display
        };
    }

    public async Task<(bool Success, string ErrorMessage)> UpdateUserAsync(EditUserViewModel model)
    {
        if (model == null) return (false, "User data is missing.");

        // Optional: Check if email is being changed and if the new email already exists for another user
        // var existingUserWithEmail = await _accountQueryDb.GetAccountByEmailAsync(model.Email);
        // if (existingUserWithEmail != null && existingUserWithEmail.Id != model.Id)
        // {
        //     return (false, "This email address is already in use by another account.");
        // }

        string? hashedPassword = null;
        if (!string.IsNullOrWhiteSpace(model.NewPassword))
        {
            if (model.NewPassword != model.ConfirmNewPassword) // Should be caught by [Compare] but good to double check
            {
                return (false, "New passwords do not match.");
            }
            hashedPassword = PasswordHelper.HashPassword(model.NewPassword);
        }

        // This method in AccountQueryDB will update the user.
        // It needs to handle the case where hashedPassword is null (meaning password shouldn't change).
        bool success = await _accountQueryDb.UpdateAccountAsync(
            model.Id, model.Name, model.Email, model.Role, hashedPassword
        );

        if (success)
        {
            return (true, "User updated successfully.");
        }
        return (false, "Failed to update user in the database.");
    }

    public async Task<(bool Success, string ErrorMessage)> DeleteUserAsync(int userId)
    {
        if (userId <= 0) return (false, "Invalid user ID.");

        // You might want to add checks here, e.g., cannot delete the last admin, etc.

        bool success = await _accountQueryDb.DeleteAccountAsync(userId); // You'll need this in DAL
        if (success)
        {
            return (true, "User deleted successfully.");
        }
        return (false, "Failed to delete user from the database.");
    }

    public async Task<List<UserViewModel>> GetAllUsersAsync()
    {
        // This method needs to be implemented in AccountQueryDB
        var accounts = await _accountQueryDb.GetAllAccountsAsync();

        var userViewModels = new List<UserViewModel>();
        foreach (var acc in accounts)
        {
            userViewModels.Add(new UserViewModel
            {
                Id = acc.Id,
                Name = acc.Name,
                Email = acc.Email,
                Role = acc.Role
            });
        }
        return userViewModels;
    }
    public async Task<(bool Success, string ErrorMessage, int? NewUserId)> AddUserAsync(AddUserViewModel model)
    {
        // Check if email already exists
        if (await _accountQueryDb.GetAccountByEmailAsync(model.Email) != null) // You'll need GetAccountByEmailAsync
        {
            return (false, "An account with this email already exists.", null);
        }

        string hashedPassword = PasswordHelper.HashPassword(model.Password); // Assuming this method exists

        Account newAccount;
        switch (model.Role.ToLowerInvariant())
        {
            case "admin":
                newAccount = new Admin(model.Name, model.Email);
                break;
            case "chef":
                newAccount = new Chef(model.Name, model.Email);
                break;
            case "user":
            default:
                newAccount = new User(model.Name, model.Email);
                break;
        }
        newAccount.SetPasswordHash(hashedPassword); // You'll need to make SetPasswordHash accessible or create a public setter

        // This method needs to be implemented in AccountQueryDB
        int newUserId = await _accountQueryDb.CreateAccountAsync(newAccount);

        if (newUserId > 0)
        {
            return (true, "User added successfully.", newUserId);
        }
        return (false, "Failed to add user to the database.", null);
    }
}
