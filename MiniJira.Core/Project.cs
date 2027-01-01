using MiniJira.Core.Tasks;
using MiniJira.Core.Users;
using System.Data;
using System.Text.RegularExpressions;

namespace MiniJira.Core.Projects
{
    public class Project
    {
        public Guid ProjectId { get; private set; }
        public string Name { get; private set; }
        public string Key { get; private set; }
        private List<ProjectMember> _members = [];
        public IReadOnlyList<ProjectMember> Members => _members.AsReadOnly();
        private const int MinAllowedCharacters = 2;
        private const int MaxNameAllowedCharacters = 100;
        private const int MaxkeyAllowedCharacters = 5;

        private List<ProjectTask> _tasks = [];
        public IReadOnlyList<ProjectTask> Tasks => _tasks.AsReadOnly();
        private int taskCount = 1;

        public Project(string name, string key, User user)
        {
            ArgumentNullException.ThrowIfNull(user);
            // KEY VALIDATIONS
            ArgumentException.ThrowIfNullOrEmpty(key);
            string normalizedKey = key.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(normalizedKey)) throw new ArgumentException("Key can`t be Empty");
            if (!IsOnlyLetters(normalizedKey)) throw new ArgumentException("Key can only contains letters.");
            int keyCount = normalizedKey.Count();
            if (keyCount < MinAllowedCharacters || keyCount > MaxkeyAllowedCharacters) throw new ArgumentException("Key length min is 2 and max is 5");

            Key = normalizedKey;

            // Name VALIDATIONS
            ArgumentException.ThrowIfNullOrEmpty(name);
            string normalizedName = name.Trim();
            if (string.IsNullOrEmpty(normalizedName)) throw new ArgumentException("Name can`t be Empty");
            int nameCount = normalizedName.Count();
            if (nameCount < MinAllowedCharacters || nameCount > MaxNameAllowedCharacters) throw new ArgumentException("Name length min is 2 and max is 100");

            Name = normalizedName;
            ProjectId = Guid.NewGuid();
            ProjectMember member = new ProjectMember(user, UserRole.Admin);
            _members.Add(member);
        }

        private static bool IsOnlyLetters(string key)
        {
            return Regex.IsMatch(key, @"^[a-zA-Z]+$");
        }

        public bool IsUserBelongToProject(Guid UserId)
        {
            return Members.Any(members => members.User.Id == UserId);
        }

        private bool IsProjectAdmin(Guid Id)
        {
            return Members.Any(m => m.User.Id == Id && m.Role == UserRole.Admin);
        }

        public void AddMember(Guid adminId, User user, UserRole role)
        {
            bool isUserBelongToproject = IsUserBelongToProject(user.Id);
            string msg = "Only Admin Can Add Project Members!";

            EnsureIsAdmin(adminId, msg);
            if (isUserBelongToproject)
                throw new InvalidOperationException("This User Already a project Member");

            ProjectMember proejctMem = new ProjectMember(user, role);
            _members.Add(proejctMem);
        }

        public void RemoveMember(Guid adminId, Guid userID)
        {
            string msg = "Only Admin Can Remove Project Members!";
            EnsureIsAdmin(adminId, msg);
            ProjectMember user = GetMemberOrThrow(userID);

            bool isAdmin = user.Role == UserRole.Admin;
            if (isAdmin && IsLastAdmin(userID)) throw new InvalidOperationException("Last Admin Can`t be Deleted");
            UnAssignOpenTasksForDeletedMember(userID);
            _members.Remove(user);
        }

        private void UnAssignOpenTasksForDeletedMember(Guid memberId)
        {
            List<ProjectTask> memberTasks =
                _tasks.Where(task => task.Assignee != null &&
                                    task.Assignee.Id == memberId &&
                                    task.Status != ProjectTaskStatus.Done).ToList();
            int tasksCount = memberTasks.Count;
            foreach (ProjectTask task in memberTasks)
            {
                task.UnAssign();
            }
        }

        private bool IsLastAdmin(Guid adminId)
        {
            List<ProjectMember> allMembers = GetAdminList();
            return allMembers.Count == 1 && allMembers[0].User.Id == adminId;
        }

        private List<ProjectMember> GetAdminList()
        {
            return _members.Where(m => m.Role == UserRole.Admin).ToList();
        }

        public void ChangeUserRole(Guid adminId, Guid userID, UserRole role)
        {
            string msg = "Only Admin Can Change Project Members Role!";
            EnsureIsAdmin(adminId, msg);
            ProjectMember user = GetMemberOrThrow(userID);

            if (IsLastAdmin(userID) && role == UserRole.Member) throw new InvalidOperationException("Last Admin Role Can`t be Changed to Member");
            int index = _members.IndexOf(user);
            _members[index] = new ProjectMember(user.User, role);
        }

        private void EnsureIsAdmin(Guid callerId, string errorMsg)
        {
            if (!IsProjectAdmin(callerId))
                throw new InvalidOperationException(errorMsg);
        }

        private ProjectMember GetMemberOrThrow(Guid userId) =>
            _members.FirstOrDefault(m => m.User.Id == userId)
                ?? throw new InvalidOperationException("This user is not a project member.");

        public void AddTask(string title, User user, TaskPriority priority, DateOnly? dueDate = null)
        {
            string key = GetTaskKey();
            GetMemberOrThrow(user.Id);

            ProjectTask task = new ProjectTask(key, title, user, priority, dueDate);
            _tasks.Add(task);
            IncrementKey();
        }

        private string GetTaskKey()
        {
            return $"{Key}-{taskCount}";
        }

        private void IncrementKey()
        {
            taskCount += 1;
        }

        public void AssignTask(Guid callerId, Guid taskId, Guid assigneeId)
        {
            // MAKE SURE TASK ID BELONG TO THIS PROJECT
            ProjectTask task = _tasks.FirstOrDefault(task => task.Id == taskId) ??
                throw new ArgumentException("This task doesn`t Exist!");

            ProjectMember caller = GetMemberOrThrow(callerId);
            ProjectMember assignee = GetMemberOrThrow(assigneeId);

            // CHECK IF TASK IS ASSIGNED OR NOT
            bool isTaskAssigned = task.IsAssigned;
            UserRole callerRole = caller.Role;

            // 1- CALLER ISN`T ADMIN
            if (callerRole != UserRole.Admin)
            {
                if (isTaskAssigned) throw new InvalidOperationException("Members can`t Re-assign tasks");
                else
                {
                    if (callerId != assigneeId)
                        throw new InvalidOperationException("Members can`t assign tasks to other members");
                }
            }

            task.SetAssignee(assignee.User);
        }

        public void RemoveTaskAssignee(Guid callerId, Guid taskId)
        {
            // MAKE SURE TASK ID BELONG TO THIS PROJECT
            ProjectTask task = _tasks.FirstOrDefault(task => task.Id == taskId) ??
                throw new ArgumentException("This task doesn`t Exist!");
            string msg = "Only Admin can Remove Task Assignee";
            EnsureIsAdmin(callerId, msg);
            task.UnAssign();
        }
    }
}
