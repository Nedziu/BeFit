using System.ComponentModel.DataAnnotations;
namespace BeFit.Models;
public class ApplicationUser : Microsoft.AspNetCore.Identity.IdentityUser
{
}
public class ExerciseType
{
    public int Id
    {
        get;
        set;
    }
    [Required, StringLength(80, MinimumLength = 2), Display(Name = "Nazwa ćwiczenia", Description = "Od 2 do 80 znaków")]
public string Name
    {
        get;
        set;
    }
     =  "";
    [StringLength(300), Display(Name = "Opis", Description = "Opcjonalny opis techniki ćwiczenia")]
public string? Description
    {
        get;
        set;
    }
}
public class TrainingSession : IValidatableObject
{
    public int Id
    {
        get;
        set;
    }
    [Required, DataType(DataType.DateTime), Display(Name = "Początek treningu")]
public DateTime StartTime
    {
        get;
        set;
    }
     =  DateTime.Now;
    [Required, DataType(DataType.DateTime), Display(Name = "Koniec treningu")]
public DateTime EndTime
    {
        get;
        set;
    }
     =  DateTime.Now.AddHours(1);
    [StringLength(200), Display(Name = "Notatka")]
public string? Notes
    {
        get;
        set;
    }
    public string UserId
    {
        get;
        set;
    }
     =  "";
    public ApplicationUser? User
    {
        get;
        set;
    }
    public ICollection<PerformedExercise> Exercises
    {
        get;
        set;
    }
     =  new List<PerformedExercise>();
    public IEnumerable<ValidationResult> Validate(ValidationContext _)
    {
        if (EndTime <= StartTime) yield return new("Koniec treningu musi być później niż początek.", new[]{nameof(EndTime)});
        if (EndTime-StartTime > TimeSpan.FromHours(12)) yield return new("Sesja nie może trwać dłużej niż 12 godzin.", new[]{nameof(EndTime)});
    }
}
public class PerformedExercise
{
    public int Id
    {
        get;
        set;
    }
    [Range(0, 1000), Display(Name = "Obciążenie (kg)")]
public decimal Weight
    {
        get;
        set;
    }
    [Range(1, 100), Display(Name = "Liczba serii")]
public int Sets
    {
        get;
        set;
    }
    [Range(1, 1000), Display(Name = "Powtórzenia w serii")]
public int Repetitions
    {
        get;
        set;
    }
    [Range(1, int.MaxValue), Display(Name = "Typ ćwiczenia")]
public int ExerciseTypeId
    {
        get;
        set;
    }
    public ExerciseType? ExerciseType
    {
        get;
        set;
    }
    [Range(1, int.MaxValue), Display(Name = "Sesja treningowa")]
public int TrainingSessionId
    {
        get;
        set;
    }
    public TrainingSession? TrainingSession
    {
        get;
        set;
    }
    public string UserId
    {
        get;
        set;
    }
     =  "";
    public ApplicationUser? User
    {
        get;
        set;
    }
}
public class ExerciseStatistic
{
    public string ExerciseName
    {
        get;
        set;
    }
     = "";
    public int TimesPerformed
    {
        get;
        set;
    }
    public int TotalRepetitions
    {
        get;
        set;
    }
    public decimal AverageWeight
    {
        get;
        set;
    }
    public decimal MaxWeight
    {
        get;
        set;
    }
}
