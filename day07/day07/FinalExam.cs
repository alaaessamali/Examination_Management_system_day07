using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public class FinalExam:Exam
    {
        public FinalExam(int time, int numberOfQuestions, Subject subject)
       : base(time, numberOfQuestions, subject)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine($"--- Final Exam for {Subject.Name} ---");

            foreach (var q in Questions)
            {
                if (q == null) continue;
                q.Display();

                Answer studentAnswer = null;
                bool valid = false;

                if (q is TrueFalseQuestion || q is ChooseOneQuestion)
                {
                    while (!valid)
                    {
                        Console.Write("Enter your answer (number): ");
                        string input = Console.ReadLine();
                        if (int.TryParse(input, out int choice) && choice >= 1 && choice <= q.Answers.Length)
                        {
                            studentAnswer = q.Answers[choice - 1];
                            valid = true;
                        }
                        else
                            Console.WriteLine("Invalid input, try again.");
                    }
                }
                else if (q is ChooseAllQuestion caq)
                {
                    while (!valid)
                    {
                        Console.Write("Enter your answers (comma separated): ");
                        string input = Console.ReadLine();
                        var parts = input.Split(',');

                        int[] selectedIds = new int[parts.Length];
                        bool allValid = true;

                        for (int i = 0; i < parts.Length; i++)
                        {
                            if (!int.TryParse(parts[i].Trim(), out selectedIds[i]) ||
                               !caq.Answers.Any(a => a.Id == selectedIds[i]))
                            {
                                allValid = false;
                                break;
                            }
                        }

                        if (allValid)
                        {
                            studentAnswer = new Answer(0, string.Join(",", selectedIds));
                            valid = true;
                        }
                        else
                            Console.WriteLine("Invalid input, try again.");
                    }
                }

                QuestionAnswerDictionary[q] = studentAnswer;
                Console.WriteLine();
            }

           
        }
    }
}
