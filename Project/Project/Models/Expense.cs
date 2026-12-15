using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models;

public class Expense
{
    public int ExpenseID {get; set;}

    public required int BudgetID {get; set;}
    public int? CategoryID {get; set;}

    public required string ExpenseName {get; set;}

    public required decimal Amount {get; set;}

    public bool IsDeleted {get; set;}

    public Budget Budget {get; set;}
    public Category Category {get; set;}
}