
namespace MiniJira.Core.Users
{
    public class UserRegistry
    {
        private readonly List<User> _users = [];
        public IReadOnlyList<User> Users => _users;
        public void Register(string name, string email)
        {
            User user = new User(name, email);
            if (IsEmailExists(user.Email)) throw new InvalidOperationException("Email is Taken");
            else _users.Add(user);
        }

        private bool IsEmailExists(string email)
        {
            return Users.Any(u => u.Email == email);
        }

        public User? GetUserById(Guid id)
        {
            return _users.SingleOrDefault(u => u.Id == id);
        }
    }
}
