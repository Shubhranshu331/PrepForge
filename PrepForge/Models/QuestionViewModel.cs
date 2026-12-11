using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PrepForge.Models
{

    public class OptionFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Option text is required")]
        [StringLength(200, ErrorMessage = "Max 200 characters")]
        public string Text { get; set; } = "";
    }

    public class QuestionFormViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please write the question")]
        [StringLength(300, MinimumLength = 10, ErrorMessage = "Between 10 and 300 characters")]
        public string Text { get; set; } = "";

        [Required(ErrorMessage = "Please add an explanation")]
        [StringLength(1000, ErrorMessage = "Max 1000 characters")]
        [Display(Name = "Explanation")]
        public string Answer { get; set; } = "";

        public Difficulty Difficulty { get; set; }

        [Required(ErrorMessage = "Pick a topic")]
        [Display(Name = "Topic")]
        public int? TopicId { get; set; }

        public int CorrectIndex { get; set; } = -1;

        public List<OptionFormViewModel> Options { get; set; } = new();

        [ValidateNever]
        public List<SelectListItem> Topics { get; set; } = new();

        public static QuestionFormViewModel Blank() => new()
        {
            Options = Enumerable.Range(0, 4).Select(_ => new OptionFormViewModel()).ToList()
        };

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (Options.Count != 4)
                yield return new ValidationResult("A question needs exactly 4 options.");
            if (CorrectIndex < 0 || CorrectIndex >= Options.Count)
                yield return new ValidationResult("Select which option is correct.", new[] { nameof(CorrectIndex) });
            var texts = Options.Select(o => o.Text.Trim().ToLower()).ToList();
            if (texts.Distinct().Count() != texts.Count)
                yield return new ValidationResult("All 4 options must be different.");
           
        }

    }


    public class QuestionRowViewModel
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";
        public string TopicName { get; set; } = "";
        public Difficulty Difficulty { get; set; }
        public int OptionCount { get; set; }
    }

    public class OptionDetailViewModel
    {
        public string Text { get; set; } = "";
        public bool IsCorrect { get; set; }
    }

    public class QuestionDetailsViewModel
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";
        public string Answer { get; set; } = "";
        public string TopicName { get; set; } = "";
        public Difficulty Difficulty { get; set; }
        public List<OptionDetailViewModel> Options { get; set; } = new();
    }

    public class QuestionListViewModel
    {
        public List<QuestionRowViewModel> Items { get; set; } = new();

        public string? Search { get; set; }
        public int? TopicId { get; set; }
        public Difficulty? Difficulty { get; set; }

        public int Page { get; set; }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }

        public List<SelectListItem> Topics { get; set; } = new();
    }

    public class PagerViewModel
    {
        public int Page { get; set; }
        public int TotalPages { get; set; }
        public Dictionary<string, string> Query { get; set; } = new();
    }
}
