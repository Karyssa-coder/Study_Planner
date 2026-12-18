namespace WinForms.Models
{
    public class ReviewItem
    {
        public int Id { get; set; }
        public string Type { get; set; } = "Quiz";
        public string Topic { get; set; } = "";
        public string Subject { get; set; } = "";
        public DateTime Date { get; set; }
        public string Notes { get; set; } = "";

        public override string ToString()
        {
            string topic = Topic.Length > 100 ? Topic.Substring(0, 100) + "..." : Topic;
            return Date.ToString("dd/MM/yyyy") + " | " + topic + " (" + Subject + ")";
        }
    }
}