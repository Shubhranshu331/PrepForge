namespace PrepForge.Models
{
    public class HomeViewModel
    {
        public string UserName { get; set; } = "Learner";

        public int TotalQuestions { get; set; }
        public int QuizzesTaken { get; set; }
        public double AverageScore { get; set; }

        public DateTime LastAttempt { get; set; }

        public List<string> Topics { get; set; } = new();
    }
}
