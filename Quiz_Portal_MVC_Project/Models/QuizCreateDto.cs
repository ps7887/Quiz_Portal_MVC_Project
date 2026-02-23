namespace Quiz_Portal_MVC_Project.Models
{
    public class QuizCreateDto
    {
        public string Title { get; set; }
        public List<QuestionDto> Questions { get; set; }
        public int TotalMarks { get; set; }

    }
}
