using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Befit.Models;

public class CompletedExercise
{
    public int Id { get; set; }

    [Required, Range(1, 100, ErrorMessage = "Liczba serii musi wynosić od 1 do 100.")]
    [Display(Name = "Liczba serii")]
    public int Sets { get; set; }

    [Required, Range(1, 500, ErrorMessage = "Liczba powtórzeń musi wynosić od 1 do 500.")]
    [Display(Name = "Powtórzenia w serii")]
    public int Reps { get; set; }

    [Required, Range(0, 1000, ErrorMessage = "Ciężar musi wynosić od 0 do 1000 kg.")]
    [Display(Name = "Ciężar (kg)")]
    public double Weight { get; set; }

    [Required, Display(Name = "Sesja treningowa")]
    public int TrainingSessionId { get; set; }
    [ForeignKey(nameof(TrainingSessionId))]
    public TrainingSession? TrainingSession { get; set; }

    [Required, Display(Name = "Rodzaj ćwiczenia")]
    public int ExerciseTypeId { get; set; }
    [ForeignKey(nameof(ExerciseTypeId))]
    public ExerciseType? ExerciseType { get; set; }
}
