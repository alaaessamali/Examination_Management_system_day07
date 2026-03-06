using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public class Answer:IComparable<Answer>
    {
        public int Id { get; set; }

        public string Text { get; set; }

        public Answer(int id, string text)
        {
            Id = id;
            Text = text;
        }

        public override string ToString()
        {
            return $"{Id}. {Text}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Answer other)
                return Id == other.Id;

            return false;
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public int CompareTo(Answer other)
        {
            return Id.CompareTo(other.Id);
        }
    }
}
