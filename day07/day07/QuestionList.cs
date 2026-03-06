using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public class QuestionList:List<Question>
    {
        private List<Question> questions = new List<Question>();
        private string fileName;

        public QuestionList(string fileName)
        {
            this.fileName = fileName;
        }

        public void Add(Question question)
        {
            questions.Add(question);

           
            using (StreamWriter sw = new StreamWriter(fileName, true)) 
            {
                sw.WriteLine($"Question: {question.Header}");
                sw.WriteLine($"Body: {question.Body}");
                sw.WriteLine($"Marks: {question.Marks}");

                if (question is TrueFalseQuestion tfq)
                {
                    sw.WriteLine($"Correct Answer: {tfq.CorrectAnswer}");
                }
                else if (question is ChooseOneQuestion coq)
                {
                    sw.WriteLine($"Correct Answer: {coq.CorrectAnswer}");
                }
                else if (question is ChooseAllQuestion caq)
                {
                    sw.Write("Correct Answers: ");
                    foreach (var a in caq.CorrectAnswers)
                        sw.Write(a + " ");
                    sw.WriteLine();
                }

                sw.WriteLine(new string('-', 50));
            }
        }

        public Question this[int index] => questions[index];
        public int Count => questions.Count;
    }
}
