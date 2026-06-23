using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
namespace UserManagementSystem
{
    public class UserManager
    {
        private List<string> _users = new List<string>();
        private int _count = 0;

        public void AddUser(string username)
        {
            _users.Add(username);
        }
    }
}


