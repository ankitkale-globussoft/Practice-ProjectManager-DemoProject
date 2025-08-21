using Practice_ProjectManager.Data;
using Practice_ProjectManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_ProjectManager.Services
{
    public class UserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public bool RegisterUser(string username, string password, string role)
        {
            if (_context.Users.Any(u => u.Username.ToLower() == username.ToLower())) return false;

            var user = new User
            {
                Username = username,
                Password = password,
                Role = role
            };

            _context.Users.Add(user);
            _context.SaveChanges();
            return true;
        }

        public User Login(string username, string password)
        {
            return _context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
        }

        public User GetUserByUsername(string username)
        {
            return _context.Users.FirstOrDefault(u => u.Username.ToLower() == username.ToLower());
        }
    }

}
