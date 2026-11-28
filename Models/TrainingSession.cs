using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Befit.Models;

public class TrainingSession
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Data rozpoczęcia jest wymagana.")]
    [Display(Name = "Rozpoczęcie treningu")]
    [DataType(DataType.DateTime)]
    public DateTime Date { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Data zakończenia jest wymagana.")]
    [Display(Name = "Zakończenie treningu")]
    [DataType(DataType.DateTime)]
    public DateTime EndTime { get; set; } = DateTime.Now.AddHours(1);

    [StringLength(500, ErrorMessage = "Notatka może mieć maksymalnie 500 znaków.")]
    [Display(Name = "Notatki")]
    public string? Notes { get; set; }

    [Required]
    public string AppUserId { get; set; } = "";
    [ForeignKey(nameof(AppUserId))]
    public IdentityUser? User { get; set; }

    public ICollection<CompletedExercise> CompletedExercises { get; set; } = new List<CompletedExercise>();
}
