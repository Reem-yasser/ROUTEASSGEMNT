using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PART02Q02
{
    internal interface IAuthenticationService
    {
        bool AuthenticateUser(string username, string pass);
        bool AuthorizeUser(string username, string role);

    }
}
