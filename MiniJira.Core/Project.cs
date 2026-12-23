using MiniJira.Core.Users;
using System.Text.RegularExpressions;

namespace MiniJira.Core.Projects
{
    public class Project
    {
        // id, members, name, key
        public Guid ProjectId { get; private set; }
        public string Name { get; private set; }
        public string Key { get; private set; }
        private List<ProjectMember> _members = [];
        public IReadOnlyList<ProjectMember> Members => _members;
        private const int MinAllowedCharacters = 2;
        private const int MaxNameAllowedCharacters = 100;
        private const int MaxkeyAllowedCharacters = 5;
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
    }
}
