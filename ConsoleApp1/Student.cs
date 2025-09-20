using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int Age { get; set; }

        public Student(int id, string name, string description, string firstName, string lastName, int age)
        {
            Id = id;
            Name = name;
            Description = description;
            FirstName = firstName;
            LastName = lastName;
            Age = age;
        }

        public int ToString (string format, IFormatProvider formatProvider)
        {
            return 0;
        }
        //изменение 
    }
}
