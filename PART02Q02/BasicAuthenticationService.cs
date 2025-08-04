using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PART02Q02
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        private List<User> users = new List<User>
    {
        new User { Username = "Reem", Password = "1234", Role = "Administrator" },
        new User { Username = "Yasser", Password = "4444", Role = "Viewer" }
    };

        public bool AuthenticateUser(string username, string password)
        {
            return users.Any(u =>
                string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(u.Password, password, StringComparison.OrdinalIgnoreCase)
            );
        }

        public bool AuthorizeUser(string username, string role)
        {
            return users.Any(u =>
                string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(u.Role, role, StringComparison.OrdinalIgnoreCase)
            );
        }
    }
}
