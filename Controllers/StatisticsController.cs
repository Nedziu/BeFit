using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace BeFit.Controllers;
[Authorize]
public class StatisticsController(ApplicationDbContext db, UserManager<ApplicationUser> users):Controller
{
    public async Task<IActionResult> Index()
    {
        var uid = users.GetUserId(User)!;
        var since = DateTime.Now.AddDays(-28);
        var data = await db.PerformedExercises.Where(x=>x.UserId==uid && x.TrainingSession!.StartTime>=since).GroupBy(x=>x.ExerciseType!.Name).Select(g=>new ExerciseStatistic{ExerciseName = g.Key, TimesPerformed = g.Count(), TotalRepetitions = g.Sum(x=>x.Sets*x.Repetitions), AverageWeight = g.Average(x=>x.Weight), MaxWeight = g.Max(x=>x.Weight)}).OrderBy(x=>x.ExerciseName).ToListAsync();
        return View(data);
    }
}
