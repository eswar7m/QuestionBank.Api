using Microsoft.AspNetCore.Mvc;
using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace QuestionBank.Api.Models
{
    public class QuestionRequest : IValidatableObject
    {
        public string Title { get; set; }
        public List<string> Options { get; set; } = new();
        public string CorrectAnswer { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // add validations
            return Enumerable.Empty<ValidationResult>();
        }
    }
}
