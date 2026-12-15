using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Project.Models;

public class ChartViewModel
{
    public List<BudgetViewModel> Budgets {get; set;} = new List<BudgetViewModel>();
    public List<Category> Categories {get; set;} = new List<Category>();
    public Budget? CurrentBudget {get; set;} = null;
    public List<Expense> CurrentExpenses {get; set;} = new List<Expense>();
    public PaginatedList<Expense>? PaginatedExpenses {get; set;} = null;

    public List<ChartSegment>? Segments {get; set;} = null;
    public decimal? TotalIncome {get; set;} = null;
    public decimal? TotalExpense {get; set;} = null;
}