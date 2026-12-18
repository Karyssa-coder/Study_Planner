using WinForms.DAL;
using WinForms.Models;

namespace WinForms.BLL
{
    public class ReviewService
    {
        private readonly ReviewDAL _dal = new ReviewDAL();
        private readonly int _userId;

        public ReviewService(string username)
        {
            UserAccount? user = new UserDAL().GetByUsername(username.Trim());
            _userId = user?.Id ?? throw new BusinessRuleException("Unknown user: " + username);
        }

        public List<ReviewItem> GetAll() => _dal.GetAll(_userId);

        public void Add(ReviewItem item)
        {
            Validate(item);
            _dal.Insert(_userId, item);
        }

        public void Update(ReviewItem item)
        {
            Validate(item);
            _dal.Update(_userId, item);
        }

        public void Delete(int id) => _dal.Delete(_userId, id);

        public ReviewItem? GetNearestPending(string type)
        {
            DateTime today = DateTime.Today;
            return GetAll()
                .Where(i => i.Type == type && i.Date.Date >= today)
                .OrderBy(i => i.Date)
                .FirstOrDefault();
        }

        private static void Validate(ReviewItem item)
        {
            if (item.Type != "Quiz" && item.Type != "Exam")
                throw new BusinessRuleException("The type must be Quiz or Exam.");

            item.Topic = (item.Topic ?? "").Trim();
            item.Subject = (item.Subject ?? "").Trim();
            item.Notes = (item.Notes ?? "").Trim();

            if (item.Topic.Length == 0)
                throw new BusinessRuleException("Please enter a topic to review.");
        }
    }
}