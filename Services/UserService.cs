using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService
    {
        private static List<User> users = new List<User>()
        {
            new User { Id = 1, Name = "Krishna", Email = "krishna@gmail.com" }
        };

        public List<User> GetAll() => users;

        public User GetById(int id) => users.FirstOrDefault(u => u.Id == id);

        public void Add(User user)
        {
            user.Id = users.Count + 1;
            users.Add(user);
        }

        public void Update(int id, User updatedUser)
        {
            var user = GetById(id);
            if (user != null)
            {
                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;
            }
        }

        public void Delete(int id)
        {
            var user = GetById(id);
            if (user != null)
                users.Remove(user);
        }
    }
}