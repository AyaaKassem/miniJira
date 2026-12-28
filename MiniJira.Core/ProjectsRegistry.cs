using MiniJira.Core.Tasks;
using MiniJira.Core.Users;
using System;
using System.Collections.Generic;
using System.Text;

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
                string members = DisplayProjectMembers(p.ProjectId);
                string tasks = DisplayProjectTasks(p.ProjectId);
                Console.WriteLine($"ProjectName: {p.Name}, projectKey: {p.Key}, ProjectId: {p.ProjectId}, Members: {members}, Tasks: {tasks}");
                //Console.WriteLine($"Tasks: {tasks}");
            }
        }

        private string DisplayProjectMembers(Guid Id)
        {
            Project project = Projects.SingleOrDefault(p => p.ProjectId == Id)!;
            StringBuilder sb = new StringBuilder("");
            foreach (ProjectMember pm in project.Members)
            {
                sb.Append($"(Name: {pm.User.Name}, Role: {pm.Role})");
            }

            return sb.ToString();

        }
        private string DisplayProjectTasks(Guid Id)
        {
            Project project = Projects.SingleOrDefault(p => p.ProjectId == Id)!;
            StringBuilder sb = new StringBuilder("");
            foreach (ProjectTask task in project.Tasks)
            {
                sb.Append($"(Title: {task.Title}, Key: {task.TaskKey}, Priority: {task.Priorty}, CreatedAt: {task.CreatedAt}, CreatedBy: {task.CreatedBy.Name}, Due: {task.DueDate})");
            }

            return sb.ToString();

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
    }
}
