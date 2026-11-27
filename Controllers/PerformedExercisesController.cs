using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
namespace BeFit.Controllers;
[Authorize]
public class PerformedExercisesController(ApplicationDbContext db, UserManager<ApplicationUser> users):Controller
{
    string Uid=>users.GetUserId(User)!;
    async Task Lists(int? type = null, int? session = null)
    {
        ViewBag.ExerciseTypeId = new SelectList(await db.ExerciseTypes.OrderBy(x=>x.Name).ToListAsync(), "Id", "Name", type);
        var sessions = await db.TrainingSessions.Where(x=>x.UserId==Uid).OrderByDescending(x=>x.StartTime).Select(x=>new{ x.Id, Name = x.StartTime.ToString("dd.MM.yyyy HH:mm")}).ToListAsync();
        ViewBag.TrainingSessionId = new SelectList(sessions, "Id", "Name", session);
    }
    public async Task<IActionResult> Index()=>View(await db.PerformedExercises.Where(x=>x.UserId==Uid).Include(x=>x.ExerciseType).Include(x=>x.TrainingSession).OrderByDescending(x=>x.TrainingSession!.StartTime).ToListAsync());
    public async Task<IActionResult> Details(int id)
    {
        var x = await db.PerformedExercises.Include(e=>e.ExerciseType).Include(e=>e.TrainingSession).SingleOrDefaultAsync(x=>x.Id==id && x.UserId==Uid);
        return x is null?NotFound():View(x);
    }
    public async Task<IActionResult> Create(int? sessionId)
    {
        await Lists(session:sessionId);
        return View();
    }
    [HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("Weight, Sets, Repetitions, ExerciseTypeId, TrainingSessionId")] PerformedExercise x)
    {
        x.UserId = Uid;
        if (!await db.TrainingSessions.AnyAsync(s=>s.Id==x.TrainingSessionId && s.UserId==Uid)) ModelState.AddModelError("TrainingSessionId", "Nieprawidłowa sesja.");
        if (!ModelState.IsValid)
        {
            await Lists(x.ExerciseTypeId, x.TrainingSessionId);
            return View(x);
        }
        db.Add(x);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Edit(int id)
    {
        var x = await db.PerformedExercises.SingleOrDefaultAsync(x=>x.Id==id && x.UserId==Uid);
        if (x is null) return NotFound();
        await Lists(x.ExerciseTypeId, x.TrainingSessionId);
        return View(x);
    }
    [HttpPost, ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, [Bind("Id, Weight, Sets, Repetitions, ExerciseTypeId, TrainingSessionId")] PerformedExercise input)
    {
        var x = await db.PerformedExercises.SingleOrDefaultAsync(x=>x.Id==id && x.UserId==Uid);
        if (x is null) return NotFound();
        if (!await db.TrainingSessions.AnyAsync(s=>s.Id==input.TrainingSessionId && s.UserId==Uid)) ModelState.AddModelError("TrainingSessionId", "Nieprawidłowa sesja.");
        if (!ModelState.IsValid)
        {
            await Lists(input.ExerciseTypeId, input.TrainingSessionId);
            return View(input);
        }
        x.Weight = input.Weight;
        x.Sets = input.Sets;
        x.Repetitions = input.Repetitions;
        x.ExerciseTypeId = input.ExerciseTypeId;
        x.TrainingSessionId = input.TrainingSessionId;
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.PerformedExercises.Include(e=>e.ExerciseType).Include(e=>e.TrainingSession).SingleOrDefaultAsync(x=>x.Id==id && x.UserId==Uid);
        return x is null?NotFound():View(x);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var x = await db.PerformedExercises.SingleOrDefaultAsync(x=>x.Id==id && x.UserId==Uid);
        if (x is null) return NotFound();
        db.Remove(x);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
