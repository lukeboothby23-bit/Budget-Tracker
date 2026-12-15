using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models;

public class Category
{
    public int CategoryID {get; set;}

    public required int UserID {get; set;}
    public required string CategoryName {get; set;}
    public string? CategoryInfo {get; set;}
    public required string CategoryColour {get; set;}

    public bool IsDeleted {get; set;}

    // Navigation
    public User User {get; set;}
    public List<Expense> Expenses {get; set;} = new();
}