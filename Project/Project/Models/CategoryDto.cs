using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Project.Models;

public class CategoryDto
{
    public string CategoryName {get; set;}
    public string CategoryInfo {get; set;}
    public string CategoryColour {get; set;}
    public int UserID {get; set;}
}