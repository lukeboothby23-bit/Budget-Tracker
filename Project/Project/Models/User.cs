using System.ComponentModel.DataAnnotations;

namespace Project.Models;

public class User
{
    public int UserID {get; set;}

    public required string Username {get; set;}
    public required string Email {get; set;}
    public required string Password {get; set;}

    public bool IsDeleted {get; set;}
    public bool IsAdmin {get; set;}

    // Navigation
    public List<Budget> Budgets {get; set;} = new();
    public List<Category> Categories {get; set;} = new();
}