using System.ComponentModel.DataAnnotations;


namespace PrepForge.Models
{
    public class TopicListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public int QuestionCount { get; set; }
    }

    public class  TopicFormViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Please enter a name")]
        [StringLength(50, ErrorMessage = "Max 50 characters")]
        public string Name { get; set; } = "";

        [StringLength(200)]
        public string? Description { get; set; }
    }
}
