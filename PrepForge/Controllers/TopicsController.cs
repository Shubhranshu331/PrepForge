using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrepForge.Data;
using PrepForge.Models;

namespace PrepForge.Controllers
{
    public class TopicsController : Controller
    {

        private readonly AppDbContext _db;
        public TopicsController(AppDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var items = await _db.Topics
                .OrderBy(t => t.Name)
                .Select(t => new TopicListViewModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    Description = t.Description,
                    QuestionCount = t.Questions.Count
                })
                .ToListAsync();
            return View(items);
        }

        public IActionResult Create() => View("Form", new TopicFormViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TopicFormViewModel vm)
        {
            if (!ModelState.IsValid) return View("Form", vm);

            _db.Topics.Add(new Topic { Name = vm.Name, Description = vm.Description });
            await _db.SaveChangesAsync();

            TempData["Success"] = $"Topic '{vm.Name}' created!";
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Edit(int id)
        {
            var topic = await _db.Topics.FindAsync(id);
            if (topic == null) return NotFound();
            return View("Form", new TopicFormViewModel { Id = topic.Id, Name = topic.Name, Description = topic.Description });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TopicFormViewModel vm)
        {
            if (!ModelState.IsValid) return View("Form", vm);

            var topic = await _db.Topics.FindAsync(vm.Id);
            if (topic == null) return NotFound();

            topic.Name = vm.Name;
            topic.Description = vm.Description;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Topic updated!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var topic = await _db.Topics.FindAsync(id);
            if (topic != null)
            {
                _db.Topics.Remove(topic);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Topic deleted.";
            }
            return RedirectToAction(nameof(Index));
        }
        //public IActionResult Index()
        //{
        //    return View();
        //}
    }
}
