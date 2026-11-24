using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Portfolio.Models;

// Checks every line of the textarea with Regex.IsMatch
public class ImageLinesAttribute : ValidationAttribute
{
    public const string Pattern = @"^https?://\S+\.(jpg|jpeg|png|gif|webp)(\?\S*)?$";

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        var text = value as string;
        if (string.IsNullOrWhiteSpace(text)) return ValidationResult.Success;

        var lines = text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        for (int i = 0; i < lines.Length; i++)
        {
            if (!Regex.IsMatch(lines[i], Pattern, RegexOptions.IgnoreCase))
                return new ValidationResult($"Line {i + 1} is not a valid image URL (http/https, ending in .jpg, .png, .gif or .webp).");
        }
        return ValidationResult.Success;
    }
}