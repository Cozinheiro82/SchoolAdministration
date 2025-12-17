using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolAdministration
{
    public class Teacher : Person
    {
        public string EmployeeID { get; private set; }
        public string Course { get; private set; }
        public Teacher(string firstName, string lastName, int age, string employeeID, string course)
            : base(firstName, lastName, age)
        {
            EmployeeID = employeeID;
            Course = course;
        }
        public override string Describe()
        {
            return $"{base.Describe()} Werknemer ID: {EmployeeID}, Les: {Course}.";
        }
    }
}
