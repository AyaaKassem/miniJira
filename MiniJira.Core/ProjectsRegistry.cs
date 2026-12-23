using MiniJira.Core.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniJira.Core.Projects
{
    public class ProjectsRegistry
    {
        private List<Project> _projects = [];
        private IReadOnlyList<Project> Projects => _projects;
        private UserRegistry userRegistry;
        public ProjectsRegistry(UserRegistry registry)
        {
            userRegistry = registry;
        }
        public void RegisterProject(string name, string key, Guid userId)
        {
            var useR = userRegistry.GetUserById(userId);
            if (useR == null) throw new InvalidOperationException("this user is not registered!");
            var isProjectExisted = IsProjectExist(key);
            if (isProjectExisted) throw new InvalidOperationException("this Project Key already taken!");
            Project project = new Project(name, key, useR);
            _projects.Add(project);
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
                var members = DisplayProjectMembers(p.ProjectId);
                if (string.IsNullOrEmpty(members)) return;
                else
                {
                    Console.WriteLine($"ProjectName: {p.Name}, projectKey: {p.Key}, ProjectId: {p.ProjectId}, Members: {members}");
                }
            }
        }

        private string? DisplayProjectMembers(Guid Id)
        {
            Project? project = Projects.SingleOrDefault(p => p.ProjectId == Id);
            if (project == null)

                return null;
            else
            {
                StringBuilder sb = new StringBuilder("");
                foreach (ProjectMember pm in project.Members)
                {
                    sb.Append($"(Name: {pm.User.Name}, Role: {pm.Role})");
                }

                return sb.ToString();
            }
        }
    }
}
