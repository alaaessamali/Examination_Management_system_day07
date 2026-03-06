using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public class Subject
    {
        public string Name { get; set; }
        private List<Student> enrolledStudents;

        public Subject(string name)
        {
            Name = name;
            enrolledStudents = new List<Student>();
        }

        public void Enroll(Student student)
        {
            if (!enrolledStudents.Contains(student))
                enrolledStudents.Add(student);
           
            enrolledStudents.Add(student);
            
       
           
        }

        public void NotifyStudents(Exam exam)
        {
            foreach (var student in enrolledStudents)
            {
                student.OnExamStarted(this, new ExamEventArgs(this, exam));
            }
        }

        public List<Student> GetEnrolledStudents()
        {
            return enrolledStudents;
        }
    }
}
