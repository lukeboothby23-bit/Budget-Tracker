using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Project.Models;

public class ExpenseViewModel
{
    public int ExpenseID {get; set;}
    public string ExpenseName {get; set;}
    public string CategoryName {get; set;}
    public decimal Amount {get; set;} 
}