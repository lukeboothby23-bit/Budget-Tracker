using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Project.Models;

public class Budget
{
    public int BudgetID {get; set;}
    public required int UserID {get; set;}
    public required string BudgetName {get; set;}
    public required decimal MaxBudget {get; set;}

    public bool IsDeleted {get; set;}=false;

    public User User {get; set;}
    public List<Expense> Expenses {get; set;} = new();
}