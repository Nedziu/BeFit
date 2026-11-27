using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BeFit.Controllers;
[Authorize]
public class TrainingSessionsController(ApplicationDbContext db, UserManager<ApplicationUser> users):Controller
{
    string Uid=>users.GetUserId(User)!;
    public async Task<IActionResult> Index()=>View(await db.TrainingSessions.Where(x=>x.UserId==Uid).OrderByDescending(x=>x.StartTime).ToListAsync());
    public async Task<IActionResult> Details(int id)
    {
        var x = await db.TrainingSessions.Include(s=>s.Exercises).ThenInclude(e=>e.ExerciseType).SingleOrDefaultAsync(x=>x.Id==id && x.UserId==Uid);
        return x is null?NotFound():View(x);
    }
    public IActionResult Create()=>View(new TrainingSession());
    [HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("StartTime, EndTime, Notes")] TrainingSession x)
    {
        x.UserId = Uid;
        if (!ModelState.IsValid) return View(x);
        db.Add(x);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var x = await db.TrainingSessions.SingleOrDefaultAsync(x=>x.Id==id && x.UserId==Uid);
        return x is null?NotFound():View(x);
    }
    [HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, [Bind("Id, StartTime, EndTime, Notes")] TrainingSession input)
    {
        var x = await db.TrainingSessions.SingleOrDefaultAsync(x=>x.Id==id && x.UserId==Uid);
        if (x is null) return NotFound();
        if (!ModelState.IsValid) return View(input);
        x.StartTime = input.StartTime;
        x.EndTime = input.EndTime;
        x.Notes = input.Notes;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.TrainingSessions.SingleOrDefaultAsync(x=>x.Id==id && x.UserId==Uid);
        return x is null?NotFound():View(x);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var x = await db.TrainingSessions.SingleOrDefaultAsync(x=>x.Id==id && x.UserId==Uid);
        if (x is null) return NotFound();
        db.Remove(x);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
