using System;
using System.Collections.Generic;
using System.Text;

namespace WinFormsApp1
{
    public class User
    {
        public int userId { get; set; }
        public string login { get; set; }
        public string password { get; set; }
        public bool isBlocked { get; set; }
        public bool isAdmin { get; set; }
    }
}
