using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models;

public class Course
{
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Course code is required.")]
    [StringLength(20)]
    [RegularExpression(@"^[A-Z]{2,6}[ -]?[0-9]{1,4}[A-Z]?$",
        ErrorMessage = "Code must look like DBMWEB1, CS 101 or IT-201 (capital letters, then numbers).")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(100)]
    public string Title { get; set; } = "";

    [Display(Name = "Year taken")]
    [Range(1, 6, ErrorMessage = "Year must be between 1 and 6.")]
    public int YearTaken { get; set; } = 1;

    [StringLength(1000)]
    public string? Description { get; set; }

    public List<Project> Projects { get; set; } = new();
}