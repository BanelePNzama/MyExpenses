using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MyExpenses.Models;

namespace MyExpenses.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ExpensesDbContext _context;

        public HomeController(ILogger<HomeController> logger, ExpensesDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Expenses()
        {
            var allExpenses = _context.Expenses.ToList();
            var totalExpenses = allExpenses.Sum(x => x.price);
            ViewBag.Expenses = totalExpenses;
            return View(allExpenses);
        }
        public IActionResult CreateEditExpenses(int? id)
        {
            if(id != null)
            {
                //Editing an expense
                var editExpense = _context.Expenses.SingleOrDefault(expenses => expenses.id == id);
                return View(editExpense);
            }
            return View();
        }
        public IActionResult DeleteExpense(int id)
        { 
            //Removing an expense
            var removeExpense = _context.Expenses.SingleOrDefault(expenses => expenses.id == id);
            _context.Expenses.Remove(removeExpense);
            _context.SaveChanges();
            return RedirectToAction("Expenses");
        }
        public IActionResult CreateEditExpensesForm(Expenses model)
        {
            if (model.id == 0)
            {
                //creating an expense
                _context.Expenses.Add(model);
            }
            else
            {
                //editing an expense
                _context.Expenses.Update(model);
            }
            _context.SaveChanges();
            return RedirectToAction("Expenses");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
