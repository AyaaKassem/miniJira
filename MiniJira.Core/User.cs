using System.Net.Mail;

namespace MiniJira.Core.Users
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        const int MinNameCharacters = 2;
        const int MaxNameCharacter = 100;
        public User(string name, string email)
        {
            ArgumentException.ThrowIfNullOrEmpty(name);
            string normalizedName = name.Trim();
            if (string.IsNullOrEmpty(normalizedName)) throw new ArgumentException("Name Can`t be Empty");
            if (normalizedName.Length < MinNameCharacters || normalizedName.Length > MaxNameCharacter)
            {
                throw new ArgumentException("Name must contain at least 2 characters and max up to 100.");
            }
            else Name = normalizedName;

            ArgumentException.ThrowIfNullOrEmpty(email);
            string normalizeEmail = email.Trim().ToLowerInvariant();
            if (string.IsNullOrEmpty(normalizeEmail)) throw new ArgumentException("Email Can`t be Empty");
            if (!IsValidEmail(normalizeEmail)) throw new ArgumentException("Please add valid Email!");
            Email = normalizeEmail;

            Id = Guid.NewGuid();
        }


        private static bool IsValidEmail(string email)
        {
            int atCount = email.Count(c => c == '@');
            if (atCount > 1) return false;

            int atIndex = email.IndexOf('@');
            string splittedEmail = email.Substring(atIndex + 1);
            if (!splittedEmail.Contains(".")) return false;

            return MailAddress.TryCreate(email, out var mailAddress)
                   && mailAddress.Address == email;
        }

    }
}
