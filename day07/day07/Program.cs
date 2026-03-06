using System;

namespace day07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject math = new Subject("Programming");

            
            Student s1 = new Student("Alaa", 1);
            Student s2 = new Student("Sara", 2);

            math.Enroll(s1);
            math.Enroll(s2);

            QuestionList Questions = new QuestionList(@"programming_question.txt");

            PracticeExam practiceExam = new PracticeExam(60, 10, math);
            FinalExam finalExam = new FinalExam(90, 10, math);

            TrueFalseQuestion q1 = new TrueFalseQuestion(
                "Q1",
                "C++ supports Object Oriented Programming?",
                5,
                new Answer(1, "True"),
                new Answer(2, "False"));

            ChooseOneQuestion q2 = new ChooseOneQuestion(
                "Q2",
                "Which keyword creates a class in C++?",
                5,
                new Answer(1, "class"),
                new Answer(2, "struct"),
                new Answer(3, "object"));

            Answer[] q3Options =
            {
                new Answer(1,"Encapsulation"),
                new Answer(2,"Polymorphism"),
                new Answer(3,"Inheritance"),
                new Answer(4,"Compilation")
            };

            Answer[] q3Correct =
            {
                q3Options[0],
                q3Options[1],
                q3Options[2]
            };

            ChooseAllQuestion q3 = new ChooseAllQuestion(
                "Q3",
                "Which are OOP principles?",
                5,
                q3Options,
                q3Correct);

            TrueFalseQuestion q4 = new TrueFalseQuestion(
                "Q4",
                "C++ is a compiled language?",
                5,
                new Answer(1, "True"),
                new Answer(2, "False"));

            ChooseOneQuestion q5 = new ChooseOneQuestion(
                "Q5",
                "Which symbol is used for single line comment?",
                5,
                new Answer(1, "//"),
                new Answer(2, "##"),
                new Answer(3, "--"));

            ChooseOneQuestion q6 = new ChooseOneQuestion(
                "Q6",
                "Which data type stores decimal numbers?",
                5,
                new Answer(1, "int"),
                new Answer(2, "float"),
                new Answer(3, "char"));

            TrueFalseQuestion q7 = new TrueFalseQuestion(
                "Q7",
                "Polymorphism means many forms.",
                5,
                new Answer(1, "True"),
                new Answer(2, "False"));

            ChooseOneQuestion q8 = new ChooseOneQuestion(
                "Q8",
                "Which keyword is used for inheritance?",
                5,
                new Answer(1, "extends"),
                new Answer(2, ":"),
                new Answer(3, "inherit"));

            Answer[] q9Options =
            {
                new Answer(1,"Stack"),
                new Answer(2,"Queue"),
                new Answer(3,"Array"),
                new Answer(4,"Printer")
            };

            Answer[] q9Correct =
            {
                q9Options[0],
                q9Options[1],
                q9Options[2]
            };

            ChooseAllQuestion q9 = new ChooseAllQuestion(
                "Q9",
                "Which are data structures?",
                5,
                q9Options,
                q9Correct);

            TrueFalseQuestion q10 = new TrueFalseQuestion(
                "Q10",
                "Pointer stores address of variable.",
                5,
                new Answer(1, "True"),
                new Answer(2, "False"));

           
            practiceExam.AddQuestion(q1);
            practiceExam.AddQuestion(q2);
            practiceExam.AddQuestion(q3);
            practiceExam.AddQuestion(q4);
            practiceExam.AddQuestion(q5);
            practiceExam.AddQuestion(q6);
            practiceExam.AddQuestion(q7);
            practiceExam.AddQuestion(q8);
            practiceExam.AddQuestion(q9);
            practiceExam.AddQuestion(q10);

            finalExam.AddQuestion(q1);
            finalExam.AddQuestion(q2);
            finalExam.AddQuestion(q3);
            finalExam.AddQuestion(q4);
            finalExam.AddQuestion(q5);
            finalExam.AddQuestion(q6);
            finalExam.AddQuestion(q7);
            finalExam.AddQuestion(q8);
            finalExam.AddQuestion(q9);
            finalExam.AddQuestion(q10);

            Questions.Add(q1);
            Questions.Add(q2);
            Questions.Add(q3);
            Questions.Add(q4);
            Questions.Add(q5);
            Questions.Add(q6);
            Questions.Add(q7);
            Questions.Add(q8);
            Questions.Add(q9);
            Questions.Add(q10);
            

            Console.WriteLine("Select Exam Type:");
            Console.WriteLine("1 - Practice Exam");
            Console.WriteLine("2 - Final Exam");

            string choice = Console.ReadLine();

            Exam selectedExam = null;

            if (choice == "1")
                selectedExam = practiceExam;
            else if (choice == "2")
                selectedExam = finalExam;
            else
            {
                Console.WriteLine("Invalid choice");
                return;
            }

            
            s1.RegisterExam(selectedExam);
            s2.RegisterExam(selectedExam);

            
            selectedExam.Start();

           
            selectedExam.ShowExam();

           
            selectedExam.Finish();

            Console.WriteLine("Exam finished.");
        }
    }
}