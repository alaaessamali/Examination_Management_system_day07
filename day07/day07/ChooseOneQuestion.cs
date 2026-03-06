using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public class ChooseOneQuestion :Question
    {
        public Answer CorrectAnswer { get; set; }

        public ChooseOneQuestion(string header, string body, int marks, Answer correct, params Answer[] others)
            : base(header, body, marks, new Answer[] { correct }.Concat(others).ToArray())
        {
            CorrectAnswer = correct;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header}: {Body}");
            for (int i = 0; i < Answers.Length; i++)
                Console.WriteLine($"{i + 1}. {Answers[i]}");
        }

        public override bool CheckAnswer(Answer studentAnswer)
        {
            return studentAnswer.Equals(CorrectAnswer);
        }
    }
}
