using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolAdministration
{
    public class Student : Person
    {
        public string StudentID { get; private set; }
        public string Program { get; private set; }
        public Student(string firstName, string lastName, int age, string studentID, string program)
            : base(firstName, lastName, age)
        {
            StudentID = studentID;
            Program = program;
        }
        public override string Describe()
        {
            return $"{base.Describe()} Student ID: {StudentID}, Vak: {Program}.";
        }
    }
}
