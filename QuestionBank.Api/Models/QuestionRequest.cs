using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace QuestionBank.Api.Models
{
    public class QuestionRequest : IValidatableObject
    {
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Options are required.")]
        public List<string> Options { get; set; } = new();
        [Required(ErrorMessage = "Correct answer is required.")]
        public string CorrectAnswer { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (Options.Count < 2)
                yield return new ValidationResult("At least 2 options are required.");
            if (!Options.Contains(CorrectAnswer))
                yield return new ValidationResult("CorrectAnswer must exist in Options.");
        }
    }
}
