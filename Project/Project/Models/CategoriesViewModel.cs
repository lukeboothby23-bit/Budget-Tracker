using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Project.Models;

public class CategoriesViewModel
{
    public string CategoryName {get; set;}
    public string CategoryInfo {get; set;}
    public int CategoryID {get; set;}
}