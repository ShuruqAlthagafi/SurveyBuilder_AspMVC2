namespace SurveyBuilder.Models
{
    public class Survey
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string OwnerUsername { get; set; }
        public List<string> Questions { get; set; } = new List<string>();


    }
}
