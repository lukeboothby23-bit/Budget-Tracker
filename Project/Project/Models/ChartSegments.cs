using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Project.Models;

public class ChartSegment
{
    public decimal width {get; set;} //  % out of 100 ||||| modulus of sum of expenses in a catagory / MaxBudget
    public decimal offset {get; set;} // % out of 100
    public Category Category {get; set;} // category of segment
}