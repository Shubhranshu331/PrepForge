using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrepForge.Data;
using PrepForge.Models;


namespace PrepForge.Controllers
{
    public class HomeController : Controller
    {
        //private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _db;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}

        public HomeController(AppDbContext db)
        {
            _db = db;
        }

        //public IActionResult Index()
        //{

        //    var vm = new HomeViewModel
        //    {
        //        UserName = "Test",
        //        TotalQuestions = 120,
        //        QuizzesTaken = 8,

        //        LastAttempt = DateTime.Now.AddDays(-2),

        //        Topics = new() { "C# Basics", "OOP", "LINQ", "SQL", "ASP.NET MVC" }
        //    };
        //    return View(vm);
        //}

        public async Task<IActionResult> Index()
        {
            var vm = new HomeViewModel
            {
                UserName = "Test",
                TotalQuestions = await _db.Questions.CountAsync(),
                QuizzesTaken = 0,
                LastAttempt = DateTime.Now,
                AverageScore = 0,
                Topics = await _db.Topics.OrderBy(t => t.Name).Select(t => t.Name).ToListAsync()
            };
            return View(vm);
        }

        
    }
}
