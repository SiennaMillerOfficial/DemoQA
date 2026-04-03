using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoQA.AutomationFramework.Models
{
    public class Student
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Hobbies { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string DateOfBirth { get; set; } = string.Empty;
        public string Subjects { get; set; } = string.Empty;
        public string CurrentAddress { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

        public Student() { }

        public Student(string firstName, string lastName, string email, string gender, string hobbies, string mobile)
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            Gender = gender;
            Hobbies = hobbies;
            Mobile = mobile;
        }
    }
}
