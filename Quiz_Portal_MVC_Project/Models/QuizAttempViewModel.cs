using System.ComponentModel.DataAnnotations;

namespace Quiz_Portal_MVC_Project.Models
{
    public class QuizAttempViewModel
    {
        [Key]
        public int Id { get; set; }
        public int QuizId { get; set; }
        public string Title { get; set; }
        public int TotalMarks { get; set; }
        public string Questions { get; set; }
        public List<QuestionDto>? QuestionList { get; set; }
      //  public List<QuestionDto>? Answers { get; set; }

    }
}
