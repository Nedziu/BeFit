using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BeFit.Controllers;
public class ExerciseTypesController(ApplicationDbContext db) : Controller
{
    [AllowAnonymous]
public async Task<IActionResult> Index()=>View(await db.ExerciseTypes.OrderBy(x=>x.Name).ToListAsync());
    [AllowAnonymous]
public async Task<IActionResult> Details(int id)
    {
        var x = await db.ExerciseTypes.FindAsync(id);
        return x is null?NotFound():View(x);
    }
    [Authorize(Roles = "Administrator")]
public IActionResult Create()=>View();
    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("Name, Description")] ExerciseType x)
    {
        if (!ModelState.IsValid) return View(x);
        db.Add(x);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles = "Administrator")]
public async Task<IActionResult> Edit(int id)
    {
        var x = await db.ExerciseTypes.FindAsync(id);
        return x is null?NotFound():View(x);
    }
    [HttpPost, Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, [Bind("Id, Name, Description")] ExerciseType x)
    {
        if (id!=x.Id) return NotFound();
        if (!ModelState.IsValid) return View(x);
        db.Update(x);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [Authorize(Roles = "Administrator")]
public async Task<IActionResult> Delete(int id)
    {
        var x = await db.ExerciseTypes.FindAsync(id);
        return x is null?NotFound():View(x);
    }
    [HttpPost, ActionName("Delete"), Authorize(Roles = "Administrator"), ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var x = await db.ExerciseTypes.FindAsync(id);
        if (x is null) return NotFound();
        db.Remove(x);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
