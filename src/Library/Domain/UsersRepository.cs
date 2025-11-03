using System.Collections.Generic;

namespace Ucu.Poo.DiscordBot.Domain
{
    public class UsersRepository
    {
        public UsersRepository()
        {
            User firstAdmin = new User("fmachadopiriz");
            firstAdmin.AddRole(Role.Admin);
            this.users.Add(firstAdmin);
        }

        private List<User> users = new List<User>();

        public User Find(string userName)
        {
            return this.users.Find(u => u.UserName == userName);
        }
    }
}
