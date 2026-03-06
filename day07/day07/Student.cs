using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public class Student
    {
        public string Name { get; set; }
        public int Id { get; set; }

        public Student(string name, int id)
        {
            Name = name;
            Id = id;
        }

        public void OnExamStarted(object sender, ExamEventArgs e)
        {
            Console.WriteLine($"[Notification] {Name}, exam for {e.Subject.Name} has started!");
        }

        public void RegisterExam(Exam exam)
        {
            exam.ExamStarted += this.OnExamStarted;
        }
    }
}
