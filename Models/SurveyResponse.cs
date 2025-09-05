namespace SurveyBuilder.Models
{
    public class SurveyResponse
    {
        public int SurveyId { get; set; }
        public List<string> Answers { get; set; } = new List<string>();

    }
}
