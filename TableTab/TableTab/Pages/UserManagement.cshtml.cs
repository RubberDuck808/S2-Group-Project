using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;

public class UserManagementModel : PageModel
{
    public List<User> Users { get; set; } = new List<User>();

    [BindProperty]
    public User NewUser { get; set; }

    public void OnGet()
    {
        // In a real application, you would fetch this from a database
        Users = new List<User>
        {
            new User { Id = 1, Name = "John Doe", Email = "john@example.com", Role = "Admin" },
            new User { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Role = "Chef" },
            new User { Id = 3, Name = "Bob Johnson", Email = "bob@example.com", Role = "User" }
        };
    }

    public IActionResult OnPostAddUser()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // In a real application, you would save to a database
        // For now, we'll just add to our in-memory list
        NewUser.Id = Users.Count + 1;
        Users.Add(NewUser);

        TempData["SuccessMessage"] = "User added successfully!";
        return RedirectToPage();
    }
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
}