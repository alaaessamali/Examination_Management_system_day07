using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public abstract class  Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public Answer[] Answers { get; set; }

        protected Question(string header, string body, int marks, Answer[] answers)
        {
            if (string.IsNullOrWhiteSpace(header) || string.IsNullOrWhiteSpace(body))
                throw new Exception("Header and Body cannot be empty");
            if (marks <= 0)
                throw new Exception("Marks must be > 0");
            if (answers == null || answers.Length == 0)
                throw new Exception("Answers cannot be empty");

            Header = header;
            Body = body;
            Marks = marks;
            Answers = answers;
        }

        public abstract void Display();
        public abstract bool CheckAnswer(Answer studentAnswer);

        public override string ToString() => $"{Header}: {Body}";

        public override bool Equals(object obj)
        {
            if (obj is Question other)
                return Header == other.Header && Body == other.Body && Marks == other.Marks;
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Header, Body, Marks);
    }
}
