using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;   
using Microsoft.EntityFrameworkCore;
using PrepForge.Data;
using PrepForge.Models;

namespace PrepForge.Controllers;            

public class QuestionsController : Controller
{
    private readonly AppDbContext _db;
    private const int PageSize = 2;
    public QuestionsController(AppDbContext db) => _db = db;

    //// ---------- LIST.  URL: /Questions ----------
    //public async Task<IActionResult> Index()
    //{
    //    var rows = await _db.Questions
    //        .AsNoTracking()
    //        .OrderBy(q => q.Id)
    //        .Select(q => new QuestionRowViewModel
    //        {
    //            Id = q.Id,
    //            Text = q.Text,
    //            TopicName = q.Topic!.Name,
    //            Difficulty = q.Difficulty,
    //            OptionCount = q.Options.Count
    //        })
    //        .ToListAsync();
    //    return View(rows);
    //}

    // ---------- LIST.  URL: /Questions ----------

    public async Task<IActionResult> Index(string? search, int? topicId, Difficulty? difficulty, int page = 1)
    {
        var query = _db.Questions.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(q => q.Text.Contains(search));
        if (topicId != null)
            query = query.Where(q => q.TopicId == topicId.Value);
        if (difficulty != null)
            query = query.Where(q => q.Difficulty == difficulty.Value);

        var total = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
        page = Math.Clamp(page, 1, totalPages);

        var items = await query
            .OrderBy(q => q.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(q => new QuestionRowViewModel
            {
                Id = q.Id,
                Text = q.Text,
                TopicName = q.Topic!.Name,
                Difficulty = q.Difficulty,
                OptionCount = q.Options.Count
            })
            .ToListAsync();

        return View(new QuestionListViewModel
        {
            Items = items,
            Search = search,
            TopicId = topicId,
            Difficulty = difficulty,
            Page = page,
            TotalPages = totalPages,
            TotalItems = total,
            Topics = await TopicItems()
        });
    }

    // ---------- DETAILS.  URL: /Questions/Details/1 ----------
    public async Task<IActionResult> Details(int id)
    {
        var q = await _db.Questions.AsNoTracking()
            .Include(x => x.Topic).Include(x => x.Options)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (q == null) return NotFound();

        return View(new QuestionDetailsViewModel
        {
            Id = q.Id,
            Text = q.Text,
            Answer = q.Answer,
            Difficulty = q.Difficulty,
            TopicName = q.Topic?.Name ?? "",
            Options = q.Options.OrderBy(o => o.Id)
                .Select(o => new OptionDetailViewModel { Text = o.Text, IsCorrect = o.IsCorrect })
                .ToList()
        });
    }

    // ---------- CREATE (step 1): show the empty form ----------
    public async Task<IActionResult> Create()
    {
        var vm = QuestionFormViewModel.Blank();
        vm.Topics = await TopicItems();
        return View("Form", vm);
    }

    // ---------- CREATE (step 2): form submitted ----------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(QuestionFormViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            vm.Topics = await TopicItems();
            return View("Form", vm);
        }

        var question = new Question
        {
            Text = vm.Text.Trim(),
            Answer = vm.Answer.Trim(),
            Difficulty = vm.Difficulty,
            TopicId = vm.TopicId!.Value
        };

        ApplyOptions(question, vm);
        _db.Questions.Add(question);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Question added!";
        return RedirectToAction(nameof(Index));
    }

    // ---------- EDIT (step 1) ----------
    public async Task<IActionResult> Edit(int id)
    {
        var q = await _db.Questions.Include(x => x.Options).FirstOrDefaultAsync(x => x.Id == id);
        if (q == null) return NotFound();

        var options = q.Options.OrderBy(o => o.Id).ToList();
        var vm = new QuestionFormViewModel
        {
            Id = q.Id,
            Text = q.Text,
            Answer = q.Answer,
            Difficulty = q.Difficulty,
            TopicId = q.TopicId,
            Options = Enumerable.Range(0, 4).Select(i => i < options.Count
                ? new OptionFormViewModel { Id = options[i].Id, Text = options[i].Text }
                : new OptionFormViewModel()).ToList(),
            CorrectIndex = options.FindIndex(o => o.IsCorrect),
            Topics = await TopicItems()
        };
        return View("Form", vm);
    }

    // ---------- EDIT (step 2) ----------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(QuestionFormViewModel vm)
    {
        if (!ModelState.IsValid)                  // ModelState (the property), not the class name
        {
            vm.Topics = await TopicItems();
            return View("Form", vm);
        }

        var q = await _db.Questions.Include(x => x.Options).FirstOrDefaultAsync(x => x.Id == vm.Id);
        if (q == null) return NotFound();

        q.Text = vm.Text.Trim();
        q.Answer = vm.Answer.Trim();
        q.Difficulty = vm.Difficulty;
        q.TopicId = vm.TopicId!.Value;
        ApplyOptions(q, vm);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Question updated!";
        return RedirectToAction(nameof(Index));
    }

    // ---------- DELETE (POST only) ----------
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var q = await _db.Questions.FindAsync(id);
        if (q != null)
        {
            _db.Questions.Remove(q);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Question deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    // ---------- helpers ----------

    // Dropdown data: Value = Id (saved), Text = Name (shown).
    private async Task<List<SelectListItem>> TopicItems() =>
        await _db.Topics
            .OrderBy(t => t.Name)
            .Select(t => new SelectListItem { Value = t.Id.ToString(), Text = t.Name })
            .ToListAsync();


    // Copies the 4 form options onto the entity. Existing rows are updated by position, missing ones are added.
    private static void ApplyOptions(Question q, QuestionFormViewModel vm)
    {
        var existing = q.Options.OrderBy(o => o.Id).ToList();
        for (int i = 0; i < vm.Options.Count; i++)
        {
            var text = vm.Options[i].Text.Trim();
            var isCorrect = i == vm.CorrectIndex;

            if (i < existing.Count)
            {
                existing[i].Text = text;
                existing[i].IsCorrect = isCorrect;
            }
            else
            {
                q.Options.Add(new AnswerOption { Text = text, IsCorrect = isCorrect });
            }
        }
    }
}