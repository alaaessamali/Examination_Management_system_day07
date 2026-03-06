using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public class ChooseAllQuestion :Question
    {
        public Answer[] CorrectAnswers { get; set; }

        public ChooseAllQuestion(string header, string body, int marks, Answer[] answers, Answer[] correctAnswers)
            : base(header, body, marks, answers)
        {
            if (correctAnswers == null || correctAnswers.Length == 0)
                throw new Exception("There must be at least one correct answer.");

            CorrectAnswers = correctAnswers;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header}: {Body}");
            for (int i = 0; i < Answers.Length; i++)
                Console.WriteLine($"{i + 1}. {Answers[i]}");
        }

        public override bool CheckAnswer(Answer studentAnswer)
        {
            var studentIds = studentAnswer.Text.Split(',')
                                 .Select(x => int.Parse(x.Trim())).ToArray();
            var correctIds = CorrectAnswers.Select(a => a.Id).ToArray();

            return correctIds.All(id => studentIds.Contains(id)) &&
                   studentIds.All(id => correctIds.Contains(id));
        }
    }
}
