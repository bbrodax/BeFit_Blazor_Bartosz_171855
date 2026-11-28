using System.ComponentModel.DataAnnotations;

namespace Befit.Models;

public class ExerciseType
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 100 znaków.")]
    [Display(Name = "Nazwa ćwiczenia")]
    public string Name { get; set; } = "";

    [StringLength(500, ErrorMessage = "Opis nie może przekroczyć 500 znaków.")]
    [Display(Name = "Opis ćwiczenia")]
    public string? Description { get; set; }

    public ICollection<CompletedExercise> CompletedExercises { get; set; } = new List<CompletedExercise>();
}
