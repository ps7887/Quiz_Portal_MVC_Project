using static System.Formats.Asn1.AsnWriter;

namespace Quiz_Portal_MVC_Project.Models
{
    public class QuizResultViewModel
    {
        public string QuizTitle { get; set; }
        public int Score { get; set; }
        public int TotalMarks { get; set; }
        public double Percentage { get; set; }
        public string Status { get; set; }
    }
}
