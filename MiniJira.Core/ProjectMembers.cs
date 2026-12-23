using MiniJira.Core.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniJira.Core.Projects
{
    public enum UserRole
    {
        Admin,
        Member
    }
    public class ProjectMember
    {
        public User User { get; private set; }
        public UserRole Role { get; private set; }

        public ProjectMember(User user, UserRole role)
        {
            User = user;
            Role = role;
        }
    }
}
