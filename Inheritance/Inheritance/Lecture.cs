using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Lecture : Person
    {
        
            private string teacherId;
            private string Subject;
            
            public Lecture(string name, int age, string teacherId, string subject) : base(name, age)
            {
               this.teacherId = teacherId;
               this.Subject = subject;
            }

            public string TeacherId
            {
                get { return teacherId; }
                set { teacherId = value; }
            }
    }
}
