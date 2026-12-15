using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Project.Models;
using Project.user;
using SQLitePCL;

namespace Project.Controllers;

public class LoginController : Controller
{

    protected readonly ProjectDbContext _context;
    private readonly _User _user;

    public LoginController(ProjectDbContext context, _User User)
    {
        _context = context;
        _user = User;
    }


    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string Username, string Password)
    {
        var login = (from u in _context.Users
                    where u.Username == Username
                    where u.Password == Password
                    select (int?)u.UserID).FirstOrDefault();
        if(login == null)
        {
            ModelState.AddModelError("All", "Incorrect Username or Password");
            return View();
        }

        var budget = (from b in _context.Budgets
                    where b.UserID == login
                    select b).FirstOrDefault();
                    
        _user.UserID = login;
        _user.CurrentBudget = budget;

        return Redirect("/Dashboard/TableView");
    }

    public IActionResult Logout()
    {
        _user.UserID = null;
        _user.CurrentBudget = null;
        return Redirect("/Login/Login");
    }

    public IActionResult Register()
    {
        return View();
    }   

    [HttpPost]
    public IActionResult Register(string username, string email, string password, string confpassword )
    {
        if (password == confpassword)
        {
            User newUser = new User
            {
                Username = username,
                Email = email,
                Password = password
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }
        else
        {
            ModelState.AddModelError("Register", "Passwords must match");
            return View();
        };
    }
}