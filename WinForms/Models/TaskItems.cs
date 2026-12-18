namespace WinForms.Models
{
    public class TaskItem
    {
        public string Name { get; set; }
        public string Subject { get; set; }
        public DateTime Deadline { get; set; }
        public bool IsCompleted { get; set; }
        public string Note { get; set; } = "";
    }
}
