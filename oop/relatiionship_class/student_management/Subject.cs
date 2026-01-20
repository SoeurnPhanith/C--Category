using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP.relatiionship_class.student_management
{
    internal class Subject
    {

        private int subjectId;
        private string subjectName;

        public Subject(int sId, string sName)
        {
            this.subjectId = sId;
            this.subjectName = sName;
        }
        public int SubjectId
        {
            get { return this.subjectId; } 
            set { this.subjectId = value; }
        }
        public string SubjectName
        {
            get { return subjectName; }
            set { this.subjectName = value; }
        }

    }
}
