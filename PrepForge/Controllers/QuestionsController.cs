
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PrepForge.Models;
using PrepForge.Data;

public class QuestionsController : Controller
{
    private readonly AppDbContext _context;

    public QuestionsController(AppDbContext context)
    {
        _context = context;
    }

    private void LoadTopics(int? selectedId = null)
    {
        ViewData["TopicId"] = new SelectList(_context.Topics.OrderBy(t => t.Name), "Id", "Name", selectedId);
    }

    // GET: QUESTIONS
    public async Task<IActionResult> Index()    
    {
        var list = await _context.Questions.Include(q => q.Topic).OrderBy(q => q.Id).ToListAsync();
        return View(list);
    }

    // GET: QUESTIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var question = await _context.Questions.Include(q => q.Topic).FirstOrDefaultAsync(m => m.Id == id);
        if (question == null)
        {
            return NotFound();
        }

        return View(question);
    }

    // GET: QUESTIONS/Create
    public IActionResult Create()
    {
        LoadTopics();
        return View();
    }

    // POST: QUESTIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Text,Answer,Difficulty,TopicId")] Question question)
    {
        if (ModelState.IsValid)
        {
            _context.Add(question);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Question added!";
            return RedirectToAction(nameof(Index));
        }
        LoadTopics(question.TopicId);
        return View(question);
    }

    // GET: QUESTIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var question = await _context.Questions.FindAsync(id);
        if (question == null)
        {
            return NotFound();
        }
        LoadTopics(question.TopicId);
        return View(question);
    }

    // POST: QUESTIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Text,Answer,Difficulty,TopicId")] Question question)
    {
        if (id != question.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(question);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!QuestionExists(question.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            TempData["Success"] = "Question updated!";
            return RedirectToAction(nameof(Index));
        }
        LoadTopics(question.TopicId);
        return View(question);
    }

    // GET: QUESTIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var question = await _context.Questions.Include(q => q.Topic).FirstOrDefaultAsync(m => m.Id == id);
        if (question == null)
        {
            return NotFound();
        }

        return View(question);
    }

    // POST: QUESTIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var question = await _context.Questions.FindAsync(id);
        if (question != null)
        {
            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Question deleted.";
        }
        return RedirectToAction(nameof(Index));
    }

    private bool QuestionExists(int? id)
    {
        return _context.Questions.Any(e => e.Id == id);
    }
}
