using MiniJira.Core.Users;
namespace MiniJira.Core.Tasks
{
    public class ProjectTask
    {
        public Guid Id { get; private set; }
        public string TaskKey { get; private set; }
        public string Title { get; private set; }
        public TaskPriority Priorty { get; private set; }
        public DateOnly? DueDate { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public User CreatedBy { get; private set; }

        const int MinAllowedTitleLength = 3;
        const int MaxAllowedTitleLength = 200;
        public ProjectTask(
            string key, string title, 
            User user, TaskPriority priorty , DateOnly? dueDate = null)
        {
            ArgumentException.ThrowIfNullOrEmpty(key);
            string normalizedKey = key.Trim();
            if (string.IsNullOrEmpty(normalizedKey)) throw new ArgumentException("Key can`t be Empty");

            ArgumentException.ThrowIfNullOrEmpty(title);
            string normalizedTitle = title.Trim();
            int titleCount = normalizedTitle.Count();
            if (titleCount < MinAllowedTitleLength || titleCount > MaxAllowedTitleLength) 
                throw new ArgumentException("Title length min is 3 and max is 200");

            if(dueDate != null)
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                if (dueDate < today) throw new ArgumentOutOfRangeException(nameof(dueDate), "Due Date cannot be in the past.");
            }

            Id = Guid.NewGuid();
            TaskKey = normalizedKey;
            Title = normalizedTitle;
            Priorty = priorty;
            DueDate = dueDate;
            CreatedAt = DateTime.UtcNow;
            CreatedBy = user;
        }

    }
}
