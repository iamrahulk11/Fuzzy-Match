namespace FuzzyMatch.Model.Response
{
    public record fuzzyMatchResponse
    {
        public string first_name { get; set; } = string.Empty;
        public string second_name { get; set; } = string.Empty;
        public string normalized_first_name { get; set; } = string.Empty;
        public string normalized_second_name { get; set; } = string.Empty;
        public double final_score { get; set; } = 100;
        public bool is_verified { get; set; }=false;
        public List<fuzzyScoreLog> log { get; set; } = new();
    }
    public record fuzzyScoreLog
    {
        public string type { get; set; } = string.Empty;
        public double point_applied { get; set; } = 0;
        public string log { get; set; } = string.Empty;
    }
}
