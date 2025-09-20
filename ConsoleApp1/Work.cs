using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Work : User
    {
        public string profession {  get; set; }

        public Work(string profession,string id,string name,string email,string password) : base(id,name,email,password)
        {
            this.profession = profession;
        }
    }
}
