using ProjectWeb.Models.Data.ProjectWorkContext;
using ProjectWeb.Models.Data.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ProjectWeb.Models.Data.Services
{
    public class UserService
    {
        private ProjectWorkContext.ProjectWorkContext _context;
        public UserService(ProjectWorkContext.ProjectWorkContext context)
        {
            _context = context;
        }

        //Authenticate user by email/password. Returns populated UserViewModel or null.
        public UserViewModel? Authenticate(string email, string password)
        {
            var user = _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user == null) return null;

            return new UserViewModel
            {
                Userid = user.Userid,
                Firstname = user.Firstname,
                Lastname = user.Lastname,
                Phonenumber = user.Phonenumber,
                Email = user.Email,
                Password = user.Password,
                Roleid = user.Roleid,
                RoleName = user.Role?.Rolename ?? string.Empty
            };
        }

        //Get all users (include Role to project RoleName)
        public List<UserViewModel> GetUsers()
        {
            var users = _context.Users.Include(u => u.Role).ToList();

            if (users == null)
            {
                return new List<UserViewModel>();
            }

            List<UserViewModel> model = users.Select(x => new UserViewModel
            {
                Userid = x.Userid,
                Firstname = x.Firstname,
                Lastname = x.Lastname,
                Phonenumber = x.Phonenumber,
                Email = x.Email,
                Password = x.Password,
                Roleid = x.Roleid,
                RoleName = x.Role?.Rolename ?? string.Empty
            }).ToList();
            return model;
        }

        //Get user by Id
        public UserViewModel GetUser(int userId)
        {
            var user = _context.Users.Include(u => u.Role).FirstOrDefault(x => x.Userid == userId);

            if (user == null)
            {
                return new UserViewModel();
            }

            UserViewModel model = new UserViewModel()
            {
                Userid = user.Userid,
                Firstname = user.Firstname,
                Lastname = user.Lastname,
                Phonenumber = user.Phonenumber,
                Email = user.Email,
                Password = user.Password,
                Roleid = user.Roleid,
                RoleName = user.Role?.Rolename ?? string.Empty
            };
            return model;
        }

        //Add user
        public bool AddUser(UserViewModel model)
        {
            User user = new User()
            {
                Firstname = model.Firstname,
                Lastname = model.Lastname,
                Phonenumber = model.Phonenumber,
                Email = model.Email,
                Password = model.Password,
                Roleid = model.Roleid
            };

            _context.Users.Add(user);
            _context.SaveChanges();
            return true;
        }

        //Update user
        public bool UpdateUser(UserViewModel model)
        {
            User user = _context.Users.Where(x => x.Userid == model.Userid).FirstOrDefault();

            if (user == null)
            {
                return false;
            }

            user.Firstname = model.Firstname;
            user.Lastname = model.Lastname;
            user.Phonenumber = model.Phonenumber;
            user.Email = model.Email;
            user.Password = model.Password;
            user.Roleid = model.Roleid;

            _context.Users.Update(user);
            _context.SaveChanges();
            return true;
        }

        //Delete user
        public bool DeleteUser(int userId)
        {
            User user = _context.Users.Where(x => x.Userid == userId).FirstOrDefault();

            if (user == null)
            {
                return false;
            }

            _context.Users.Remove(user);
            _context.SaveChanges();
            return true;
        }

        // Return select list limited to Farmer and Officer roles
        public IEnumerable<SelectListItem> GetRoleSelectList()
        {
            return _context.Roles
                .Where(r => r.Rolename == "Farmer" || r.Rolename == "Officer")
                .OrderBy(r => r.Rolename)
                .Select(r => new SelectListItem
                {
                    Value = r.Roleid.ToString(),
                    Text = r.Rolename
                })
                .ToList();
        }

        public bool ProfileChange(UserViewModel model)
        {
            var user = _context.Users.FirstOrDefault(u => u.Userid == model.Userid);
            if (user == null) return false;

            user.Firstname = model.Firstname;
            user.Lastname = model.Lastname;
            user.Email = model.Email;
            user.Phonenumber = model.Phonenumber;

            _context.SaveChanges();
            return true;
        }

        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var user = _context.Users.FirstOrDefault(u => u.Userid == userId);
            if (user == null) return false;

            if (user.Password != oldPassword) // NOTE: if you hash passwords, use a hash comparison here
                return false;

            user.Password = newPassword;
            _context.SaveChanges();
            return true;
        }

    }
}
