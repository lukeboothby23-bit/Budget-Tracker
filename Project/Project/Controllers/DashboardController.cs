using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Project.Models;
using Project.user;
using SQLitePCL;


namespace Project.Controllers;

public class DashboardController : Controller
{
    protected readonly ProjectDbContext _context;
    private readonly _User _user;

    public DashboardController(ProjectDbContext context, _User User)
    {
        _context = context;
        _user = User;
    }

    [HttpGet]
    public IActionResult ChartView()
    {
        List<BudgetViewModel>? Budgets = (
                    from b in _context.Budgets
                    where b.UserID == _user.UserID
                    select new BudgetViewModel
                    {
                        BudgetID = b.BudgetID,
                        BudgetName = b.BudgetName,
                        MaxBudget = b.MaxBudget
                    }
                    ).ToList();

        List<Category>? Categories = (
                    from c in _context.Categories
                    where c.UserID == _user.UserID
                    select c
                    ).ToList();

        List<Expense> CurrentExpenses = (
                    from e in _context.Expenses
                    join c in _context.Categories
                    on e.CategoryID equals c.CategoryID
                    where e.IsDeleted != true
                    where e.Budget == _user.CurrentBudget
                    orderby c.CategoryID
                    select e
        ).ToList();

        var tempSegments = (
                    from c in _context.Categories
                    join e in _context.Expenses
                    on c.CategoryID equals e.CategoryID
                    where e.IsDeleted != true
                    where e.BudgetID == _user.CurrentBudget.BudgetID
                    group e by e.Category into g
                    select new
                    {
                        width = g.Select(x => x.Amount).ToList(),
                        Category = g.Key

                    }
        ).ToList();

        decimal TotalIncome = (
            from e in _context.Expenses
            where e.BudgetID == _user.CurrentBudget.BudgetID
            where e.Amount > 0
            where e.IsDeleted != true
            select e.Amount
        ).ToList().Sum();

        decimal TotalExpense = (
            from e in _context.Expenses
            where e.BudgetID == _user.CurrentBudget.BudgetID
            where e.Amount < 0
            where e.IsDeleted != true
            select e.Amount
        ).ToList().Sum();

        decimal temp = 25;
        List<ChartSegment> Segments = new List<ChartSegment>();

        if (TotalIncome + Math.Abs(TotalExpense) < _user.CurrentBudget.MaxBudget )
        {
            foreach (var item in tempSegments)
            {
                ChartSegment tempSegment = new ChartSegment
                {
                    width = Math.Abs(item.width.Sum()) / _user.CurrentBudget.MaxBudget * 100,
                    offset = temp,
                    Category = item.Category

                };
                temp += item.width.Sum() / _user.CurrentBudget.MaxBudget * 100;
                Segments.Add(tempSegment);
            };
        } else {
            foreach (var item in tempSegments)
            {
                decimal MaxChartValue = Math.Abs(TotalExpense)+TotalIncome;
                ChartSegment tempSegment = new ChartSegment
                {
                    width = Math.Abs(item.width.Sum()) / MaxChartValue * 100,
                    offset = temp,
                    Category = item.Category

                };
                temp += Math.Abs(item.width.Sum()) / MaxChartValue * 100;
                Segments.Add(tempSegment);
            };            
        };


        ChartViewModel model = new ChartViewModel
        {
            Budgets = Budgets, // list of all budgets linked to an account
            Categories = Categories, // list of all Categories linked to an account
            CurrentBudget = _user.CurrentBudget, // currently selected budget
            CurrentExpenses = CurrentExpenses,
            Segments = Segments,
            TotalExpense = TotalExpense,
            TotalIncome = TotalIncome
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> TableView(int? page)
    {
        int pageNumber = (page ?? 1);
        int pageSize = 10;

        List<BudgetViewModel>? Budgets = (
                    from b in _context.Budgets
                    where b.UserID == _user.UserID
                    select new BudgetViewModel
                    {
                        BudgetID = b.BudgetID,
                        BudgetName = b.BudgetName,
                        MaxBudget = b.MaxBudget
                    }
                    ).ToList();

        List<Category>? Categories = (
                    from c in _context.Categories
                    where c.UserID == _user.UserID
                    select c
                    ).ToList();

        var expenseSource = from e in _context.Expenses
                    join c in _context.Categories
                    on e.CategoryID equals c.CategoryID
                    where e.Budget == _user.CurrentBudget
                    where e.IsDeleted != true
                    select e;

        var paginatedExpenses = await PaginatedList<Expense>.CreateAsync(expenseSource, pageNumber, pageSize);

        ChartViewModel model = new ChartViewModel
        {
            Budgets = Budgets, // list of all budgets linked to an account
            Categories = Categories, // list of all Categories linked to an account
            CurrentBudget = _user.CurrentBudget, // currently selected budget
            PaginatedExpenses = paginatedExpenses
        };

        return View(model);
    }


    [HttpGet]
    public async Task<IActionResult> Settings(int? page)
    {
        int pageNumber = (page ?? 1);
        int pageSize = 4;

        var source = from c in _context.Categories
                     where c.UserID == _user.UserID
                     select new CategoriesViewModel
                     {
                         CategoryName = c.CategoryName,
                         CategoryInfo = c.CategoryInfo,
                         CategoryID = c.CategoryID,
                     };

        var model = await PaginatedList<CategoriesViewModel>.CreateAsync(source, pageNumber, pageSize);

        return View(model);
    }

    [HttpPost]
    public IActionResult AddCategory(string Name, string Info)
    {
        var NewCategory = new Category
        {
            UserID = (int)_user.UserID,
            CategoryName = Name,
            CategoryInfo = Info,
            CategoryColour = CreateCategoryColour()
        };
        _context.Categories.Add(NewCategory);
        _context.SaveChanges();

        return RedirectToAction("Settings");
    }

    [HttpPost]
    public IActionResult AddExpense(string ExpenseName, string Amount, int CategoryID)
    {
        Expense newExpense = new Expense
        {
            BudgetID = _user.CurrentBudget.BudgetID,
            ExpenseName = ExpenseName,
            Amount = -decimal.Parse(Amount),
            CategoryID = CategoryID
        };
        _context.Expenses.Add(newExpense);
        _context.SaveChanges();

        var referer = Request.Headers["Referer"].ToString();
        return Redirect(referer);
    }

    [HttpPost]
    public IActionResult AddIncome(string IncomeName, string Amount, int CategoryID)
    {
        Expense newExpense = new Expense
        {
            BudgetID = _user.CurrentBudget.BudgetID,
            ExpenseName = IncomeName,
            Amount = decimal.Parse(Amount),
            CategoryID = CategoryID
        };
        _context.Expenses.Add(newExpense);
        _context.SaveChanges();

        var referer = Request.Headers["Referer"].ToString();
        return Redirect(referer);
    }

    [HttpPost]
    public IActionResult AddBudget(string BudgetName, decimal MaxBudget)
    {
        Budget newBudget = new Budget
        {
            UserID = (int)_user.UserID,
            BudgetName = BudgetName,
            MaxBudget = MaxBudget
        };

        _context.Budgets.Add(newBudget);
        _context.SaveChanges();

        var referer = Request.Headers["Referer"].ToString();
        return Redirect(referer);
    }

    [HttpPost]
    public IActionResult SelectBudget(int NewBudget)
    {

        _user.CurrentBudget = (
            from b in _context.Budgets
            where b.BudgetID == NewBudget
            select b).SingleOrDefault();

        var referer = Request.Headers["Referer"].ToString();
        return Redirect(referer);
    }

    public IActionResult EditAccount(string ToChange, string NewVal, string ConfirmVal)
    {
        var user = _context.Users.FirstOrDefault(u => u.UserID == _user.UserID);

        if (user == null)
            return NotFound();

        if (NewVal == ConfirmVal)
        {
            switch (ToChange)
            {
                case "Email":
                    user.Email = NewVal;
                    break;

                case "Username":
                    user.Username = NewVal;
                    break;

                case "Password":
                    user.Password = NewVal;
                    break;

                default:
                    break;
            }
        }


        _context.SaveChanges();
        return RedirectToAction("Settings");
    }

    public IActionResult DeleteExpense(int ExpenseID)
    {
        var query = (
            from e in _context.Expenses
            where e.ExpenseID == ExpenseID
            select e).FirstOrDefault();
        query.IsDeleted = true;
        _context.SaveChanges();
        return RedirectToAction("TableView");
    }

    public string CreateCategoryColour()
    {
        var random = new Random();
        string colour = String.Format("#{0:X6}", random.Next(0x1000000));
        return colour;
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
