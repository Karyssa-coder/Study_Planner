using System.Text.Json;

namespace Study_Planner_DL
{
    public class TaskRepository
    {
        private readonly string _filePath;
        private readonly List<StudyItem> _items;

        public TaskRepository(string? filePath = null)
        {
            _filePath = filePath ?? Path.Combine(AppContext.BaseDirectory, "tasks.json");
            _items = Load();
        }

        // All items belonging to one user, oldest first
        public IReadOnlyList<StudyItem> GetAll(string owner)
        {
            return _items
                .Where(i => IsOwner(i, owner))
                .OrderBy(i => i.Id)
                .ToList();
        }

        public IReadOnlyList<StudyItem> GetByType(string owner, StudyItemType type)
        {
            return GetAll(owner)
                .Where(i => i.Type == type)
                .ToList();
        }

        public StudyItem? GetById(int id, string owner)
        {
            return _items.FirstOrDefault(i => i.Id == id && IsOwner(i, owner));
        }

        public StudyItem Add(string owner, StudyItemType type, string title, DateTime? dueDate = null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(owner);
            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            var item = new StudyItem
            {
                Id = NextId(),
                Owner = owner,
                Type = type,
                Title = title.Trim(),
                DueDate = dueDate,
                IsDone = false
            };

            _items.Add(item);
            Save();
            return item;
        }

        // Updates title, due date and done status of an item the owner already has.
        // Returns false if no matching item exists for that owner.
        public bool Update(int id, string owner, string title, DateTime? dueDate, bool isDone)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(title);

            StudyItem? item = GetById(id, owner);
            if (item == null)
            {
                return false;
            }

            item.Title = title.Trim();
            item.DueDate = dueDate;
            item.IsDone = isDone;
            Save();
            return true;
        }

        public bool Remove(int id, string owner)
        {
            StudyItem? item = GetById(id, owner);
            if (item == null)
            {
                return false;
            }

            _items.Remove(item);
            Save();
            return true;
        }

        private static bool IsOwner(StudyItem item, string owner)
        {
            return string.Equals(item.Owner, owner, StringComparison.OrdinalIgnoreCase);
        }

        private int NextId()
        {
            return _items.Count == 0 ? 1 : _items.Max(i => i.Id) + 1;
        }

        private List<StudyItem> Load()
        {
            if (!File.Exists(_filePath))
            {
                return new List<StudyItem>();
            }

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<StudyItem>>(json) ?? new List<StudyItem>();
        }

        private void Save()
        {
            string json = JsonSerializer.Serialize(_items, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}