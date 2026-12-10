namespace PrepForge.Models
{
    public class Question
    {
        public int Id { get; set; }
        public string Text { get; set; } = "";
        public string Answer { get; set; } = "";
        public Difficulty Difficulty { get; set; }

        public int TopicId { get; set; }

        public Topic? Topic { get; set; }

        public List<AnswerOption> Options { get; set; } = new();
    }
}
