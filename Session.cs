using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test
{
    internal static class Session
    {
        public static User user {  get; set; }
    }

    internal class User
    {
        public Role role { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string MiddleName { get; set; }

        public enum Role
        {
            Ghost,
            User,
            Manager,
            Admin
        };
    }
}
