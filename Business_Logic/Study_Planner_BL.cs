using Study_Planner_DL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Study_Planner
{
    internal enum SignUpResult
    {
        Success,
        EmptyFields,
        PasswordTooShort,
        UsernameTaken
    }

    internal enum TaskResult
    {
        Success,
        EmptyTitle,
        TitleTooLong,
        DuplicateTitle,
        NotFound
    }

    // Business rules for the Study Planner. The console app should call this class
    // instead of talking to UserRepository or TaskRepository directly.
    internal class Study_Planner_BL
    {
        private const int MinPasswordLength = 4;
        private const int MaxTitleLength = 100;

        private readonly UserRepository _users;
        private readonly TaskRepository _tasks;

        public Study_Planner_BL(UserRepository users, TaskRepository tasks)
        {
            _users = users;
            _tasks = tasks;
        }

        // ===== Authentication =====

        public bool IsLoginValid(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            return _users.IsValidLogin(username.Trim(), password);
        }

        public SignUpResult SignUp(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                return SignUpResult.EmptyFields;
            }

            if (password.Length < MinPasswordLength)
            {
                return SignUpResult.PasswordTooShort;
            }

            var user = new UserData { Username = username.Trim(), Password = password };
            return _users.Add(user) ? SignUpResult.Success : SignUpResult.UsernameTaken;
        }

        // ===== Study items (assignments, projects, activities, reviewers) =====

        public IReadOnlyList<StudyItem> GetItems(string owner, StudyItemType type)
        {
            return _tasks.GetByType(owner, type);
        }

        public TaskResult AddTask(string owner, StudyItemType type, string title, DateTime? dueDate = null)
        {
            TaskResult check = ValidateTitle(owner, type, title, null);
            if (check != TaskResult.Success)
            {
                return check;
            }

            _tasks.Add(owner, type, title, dueDate);
            return TaskResult.Success;
        }

        public TaskResult UpdateTask(string owner, int id, string newTitle, DateTime? dueDate, bool isDone)
        {
            StudyItem? existing = _tasks.GetById(id, owner);
            if (existing == null)
            {
                return TaskResult.NotFound;
            }

            TaskResult check = ValidateTitle(owner, existing.Type, newTitle, id);
            if (check != TaskResult.Success)
            {
                return check;
            }

            return _tasks.Update(id, owner, newTitle, dueDate, isDone)
                ? TaskResult.Success
                : TaskResult.NotFound;
        }

        public TaskResult SetDone(string owner, int id, bool isDone)
        {
            StudyItem? existing = _tasks.GetById(id, owner);
            if (existing == null)
            {
                return TaskResult.NotFound;
            }

            return _tasks.Update(id, owner, existing.Title, existing.DueDate, isDone)
                ? TaskResult.Success
                : TaskResult.NotFound;
        }

        public TaskResult RemoveTask(string owner, int id)
        {
            return _tasks.Remove(id, owner) ? TaskResult.Success : TaskResult.NotFound;
        }

        // Items that are not done and whose due date has passed
        public IReadOnlyList<StudyItem> GetOverdueItems(string owner, DateTime today)
        {
            return _tasks.GetAll(owner)
                .Where(i => !i.IsDone && i.DueDate.HasValue && i.DueDate.Value.Date < today.Date)
                .ToList();
        }

        // Checks the title rules. ignoreId lets an update keep its own current title.
        private TaskResult ValidateTitle(string owner, StudyItemType type, string title, int? ignoreId)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return TaskResult.EmptyTitle;
            }

            string clean = title.Trim();
            if (clean.Length > MaxTitleLength)
            {
                return TaskResult.TitleTooLong;
            }

            bool duplicate = _tasks.GetByType(owner, type).Any(i =>
                i.Id != ignoreId &&
                string.Equals(i.Title, clean, StringComparison.OrdinalIgnoreCase));

            return duplicate ? TaskResult.DuplicateTitle : TaskResult.Success;
        }
    }
}