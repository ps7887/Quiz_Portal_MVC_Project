namespace Quiz_Portal_MVC_Project.Models
{
    public class QuizViewModel
    {
        public int QuizId { get; set; }
        public string Title { get; set; }
        public int TotalMarks { get; set; }
        public List<QuestionDto> Questions { get; set; }
        public List<QuestionDto> QuestionList { get; set; }

    }
}
