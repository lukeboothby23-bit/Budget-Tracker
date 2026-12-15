using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Project.Models;

public class BudgetViewModel
{
    public  int BudgetID{get; set;}
    public  string  BudgetName {get; set;}
    public  decimal MaxBudget {get; set;}

}