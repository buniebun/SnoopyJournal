using Microsoft.AspNetCore.Mvc;
using SnoopyJournal.Data;
using SnoopyJournal.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace SnoopyJournal.Controllers
{
    public class JournalController : Controller
    {
        private readonly ApplicationDbContext _dbContext;

        public JournalController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(JournalEntry entry)
        {
            entry.Id = Guid.NewGuid();
            entry.DateCreated = DateTime.Now;

            await _dbContext.JournalEntries.AddAsync(entry);
            await _dbContext.SaveChangesAsync();

            return RedirectToAction("List");
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var entries = await _dbContext.JournalEntries.ToListAsync();
            return View(entries);
        }

        // GET: Load entry into edit form
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var entry = await _dbContext.JournalEntries.FindAsync(id);
            if (entry == null) return NotFound();
            return View(entry);
        }

        // POST: Save updated entry
        [HttpPost]
        public async Task<IActionResult> Edit(JournalEntry updatedEntry)
        {
            var entry = await _dbContext.JournalEntries.FindAsync(updatedEntry.Id);
            if (entry == null) return NotFound();

            entry.Category = updatedEntry.Category;
            entry.Author = updatedEntry.Author;
            entry.Description = updatedEntry.Description;

            await _dbContext.SaveChangesAsync();

            return RedirectToAction("List");
        }

        // POST: Delete entry
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var entry = await _dbContext.JournalEntries.FindAsync(id);
            if (entry == null) return NotFound();

            _dbContext.JournalEntries.Remove(entry);
            await _dbContext.SaveChangesAsync();

            return RedirectToAction("List");
        }
    }
}