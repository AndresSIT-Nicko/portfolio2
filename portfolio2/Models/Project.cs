using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models;

public class Project
{
    public int ProjectId { get; set; }

    [Display(Name = "Course")]
    [Range(1, int.MaxValue, ErrorMessage = "Please select a course.")]
    public int CourseId { get; set; }

    [Required(ErrorMessage = "Title is required.")]
    [StringLength(150)]
    public string Title { get; set; } = "";

    [StringLength(2000)]
    public string? Description { get; set; }

    [Display(Name = "YouTube link")]
    [StringLength(255)]
    [RegularExpression(@"^https?://(www\.)?(youtube\.com/(watch\?v=|shorts/)|youtu\.be/)[A-Za-z0-9_-]{11}\S*$",
        ErrorMessage = "Enter a valid YouTube link (youtube.com/watch?v=..., youtu.be/... or youtube.com/shorts/...).")]
    public string? VideoUrl { get; set; }

    [Display(Name = "Image URLs (one per line)")]
    [ImageLines]
    public string? ImagesText { get; set; }

    // Display only
    public string CourseCode { get; set; } = "";
    public string CourseTitle { get; set; } = "";
    public List<ProjectImage> Images { get; set; } = new();
}