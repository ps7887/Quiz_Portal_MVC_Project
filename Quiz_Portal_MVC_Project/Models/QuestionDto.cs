namespace Quiz_Portal_MVC_Project.Models
{
    public class QuestionDto
    {
        public string? Question { get; set; }
        public List<string>? Options { get; set; }
        public int CorrectAnswer { get; set; }
        public int Marks { get; set; }
    }
}
