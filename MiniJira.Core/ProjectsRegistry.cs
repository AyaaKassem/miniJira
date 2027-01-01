using MiniJira.Core.Tasks;
using MiniJira.Core.Users;


namespace MiniJira.Core.Projects
{
    public class ProjectsRegistry
    {
        private List<Project> _projects = [];
        public IReadOnlyList<Project> Projects => _projects;
        private UserRegistry userRegistry;
        public ProjectsRegistry(UserRegistry registry)
        {
            userRegistry = registry;
        }
        public Project RegisterProject(string name, string key, Guid userId)
        {
            var useR = userRegistry.GetUserById(userId);
            if (useR == null) throw new InvalidOperationException("this user is not registered!");
            var isProjectExisted = IsProjectExist(key);
            if (isProjectExisted) throw new InvalidOperationException("this Project Key already taken!");
            Project project = new Project(name, key, useR);
            _projects.Add(project);

            return project;
        }

        private bool IsProjectExist(string key)
        {
            string normalizedkey = key.Trim();
            return _projects.Any(p => string.Equals(p.Key, normalizedkey, StringComparison.OrdinalIgnoreCase));
        }

        public void DisplayProjects()
        {
            foreach (Project p in Projects)
            {
                Console.WriteLine();
                Console.WriteLine($"=== {p.Key} | {p.Name} | {p.ProjectId} ===");
                DisplayProjectMembers(p);
                DisplayProjectTasks(p);
            }
        }

        private void DisplayProjectMembers(Project project)
        {
            Console.WriteLine();
            Console.WriteLine($"{"Member",-20} {"Role",-10}");
            Console.WriteLine(new string('-', 31));

            foreach (ProjectMember pm in project.Members)
            {
                Console.WriteLine($"{pm.User.Name,-20} {pm.Role,-10}");
            }
        }

        private void DisplayProjectTasks(Project project)
        {
            Console.WriteLine();
            Console.WriteLine($"{"Key",-7} {"Title",-18} {"Status",-11} {"Assignee",-13} {"Priority",-8} {"Due",-10} {"Created",-11} {"By",-13}");
            Console.WriteLine(new string('-', 98));

            foreach (ProjectTask task in project.Tasks)
            {
                Console.WriteLine(
                    $"{task.TaskKey,-7} {task.Title,-18} {task.Status,-11} " +
                    $"{task.Assignee?.Name ?? "-",-13} {task.Priorty,-8} " +
                    $"{task.DueDate?.ToString("yyyy-MM-dd") ?? "-",-10} " +
                    $"{task.CreatedAt,-11:MM-dd HH:mm} {task.CreatedBy.Name,-13}");
            }
        }
        public void AddProjectMember(Guid projectId, Guid adminId, Guid userId, UserRole role = UserRole.Member)
        {
            var useR = GetUserById(userId, "User");
            var admin = GetUserById(adminId, "Admin");
            Project project = GetProjectById(projectId);
            project.AddMember(adminId, useR, role);
        }

        public void RemoveProjectMember(Guid projectId, Guid adminId, Guid userId)
        {
            var useR = GetUserById(userId, "User");
            var admin = GetUserById(adminId, "Admin");
            Project project = GetProjectById(projectId);
            project.RemoveMember(adminId, userId);
        }

        public void ChangeUserRole(Guid projectId, Guid adminId, Guid userId, UserRole role)
        {
            var useR = GetUserById(userId, "User");
            var admin = GetUserById(adminId, "Admin");
            Project project = GetProjectById(projectId);
            project.ChangeUserRole(adminId, userId, role);
        }

        private Project GetProjectById(Guid Id)
        {
            return Projects.FirstOrDefault(p => p.ProjectId == Id) ??
                throw new InvalidOperationException("This Project is not Exist");
        }

        private User GetUserById(Guid Id, string role)
        {
            return userRegistry.GetUserById(Id) ?? throw new InvalidOperationException($"this {role} is not Registered!");
        }

        public void AddProjectTask(Guid projectId, Guid userId, string title, TaskPriority priority = TaskPriority.Medium, DateOnly? dueDate = null)
        {
            User user = GetUserById(userId, "User");
            Project project = GetProjectById(projectId);

            project.AddTask(title, user, priority, dueDate);
        }

        public void AddTaskAssignee(Guid caller, Guid projectID, Guid taskId, Guid assigneeId)
        {
            User validCaller = GetUserById(caller, "User");
            User validAssignee = GetUserById(assigneeId, "User");
            Project project = GetProjectById(projectID);

            project.AssignTask(validCaller.Id, taskId, validAssignee.Id);
        }

        public void RemoveAssignee(Guid caller, Guid projectID, Guid taskId)
        {
            User validCaller = GetUserById(caller, "User");
            Project project = GetProjectById(projectID);

            project.RemoveTaskAssignee(validCaller.Id, taskId);
        }
    }
}
