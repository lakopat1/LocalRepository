using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class User
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }

        public User(string id, string name, string email, string password)
        {
            Id = id;
            Name = name;
            Email = email;
            Password = password;
        }

        public override string ToString()
        {
            return Id;
        }

        public List<User> Users { get; set; } = new List<User>();

        //dndndsk
        //dsmfksdmfsd
        Dictionary<string, string> UserNames { get; }










        //какой-то функционал 

    }
}
