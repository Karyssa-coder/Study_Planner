using WinForms.DAL;
using WinForms.Models;

namespace WinForms.BLL
{
    public record TaskSummary(int Completed, int Pending, int Missed, int Total);

    public class TaskService
    {
        private static readonly string[] ValidCategories = { "Activity", "Project", "Assignment" };

        private readonly TaskDAL _dal = new TaskDAL();
        private readonly int _userId;

        public TaskService(string username)
        {
            UserAccount? user = new UserDAL().GetByUsername(username.Trim());
            _userId = user?.Id ?? throw new BusinessRuleException("Unknown user: " + username);
        }

        public List<TaskItem> GetAll(string category) => _dal.GetAll(_userId, category);

        public void Add(string category, TaskItem item)
        {
            Validate(category, item);

            // Rule: new items can't be dated in the past
            if (item.Deadline.Date < DateTime.Today)
                throw new BusinessRuleException("The deadline cannot be in the past.");

            _dal.Insert(_userId, category, item);
        }

        public void Update(string category, TaskItem item)
        {
            Validate(category, item);
            _dal.Update(_userId, category, item);
        }

        public void SetCompleted(string category, int id, bool completed) =>
            _dal.SetCompleted(_userId, category, id, completed);

        public void Delete(string category, int id) =>
            _dal.Delete(_userId, category, id);

        public TaskSummary GetSummary(string category)
        {
            List<TaskItem> items = GetAll(category);
            DateTime today = DateTime.Today;

            return new TaskSummary(
                Completed: items.Count(i => i.IsCompleted),
                Pending: items.Count(i => !i.IsCompleted && i.Deadline.Date >= today),
                Missed: items.Count(i => !i.IsCompleted && i.Deadline.Date < today),
                Total: items.Count);
        }

        // The nearest unfinished item, used by the Due and Note panels
        public TaskItem? GetNearestPending(string category)
        {
            DateTime today = DateTime.Today;
            return GetAll(category)
                .Where(i => !i.IsCompleted && i.Deadline.Date >= today)
                .OrderBy(i => i.Deadline)
                .FirstOrDefault();
        }

        private static void Validate(string category, TaskItem item)
        {
            if (!ValidCategories.Contains(category))
                throw new BusinessRuleException("Unknown category: " + category);

            item.Name = (item.Name ?? "").Trim();
            item.Subject = (item.Subject ?? "").Trim();
            item.Note = (item.Note ?? "").Trim();

            if (item.Name.Length == 0)
                throw new BusinessRuleException("Please enter an input.");
            if (item.Name.Length > 100)
                throw new BusinessRuleException("The name must be 100 characters or fewer.");
        }
    }
}