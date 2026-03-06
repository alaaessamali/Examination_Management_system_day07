using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public abstract class Exam : ICloneable, IComparable<Exam>
    {
        public delegate void ExamStartedHandler(object sender, ExamEventArgs e);
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }
        public Dictionary<Question, Answer> QuestionAnswerDictionary { get; set; }
        public Subject Subject { get; set; }
        public ExamMode Mode { get; set; }

        public event ExamStartedHandler ExamStarted;

        public Exam(int time, int numberOfQuestions, Subject subject)
        {
            if (time <= 0 || numberOfQuestions <= 0)
                throw new Exception("Time and NumberOfQuestions must be > 0");

            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Subject = subject;
            Questions = new Question[numberOfQuestions];
            QuestionAnswerDictionary = new Dictionary<Question, Answer>();
            Mode = ExamMode.Queued;
        }

        public virtual void Start()
        {
            Mode = ExamMode.Starting;

            
            ExamStarted?.Invoke(this, new ExamEventArgs(Subject, this));
        }

        public virtual void Finish()
        {
            Mode = ExamMode.Finished;
        }

        public abstract void ShowExam();

        public int CompareTo(Exam other)
        {
            int timeCompare = Time.CompareTo(other.Time);
            if (timeCompare != 0) return timeCompare;

            return NumberOfQuestions.CompareTo(other.NumberOfQuestions);
        }
        public void AddQuestion(Question q)
        {
            for (int i = 0; i < Questions.Length; i++)
            {
                if (Questions[i] == null)
                {
                    Questions[i] = q;
                    return;
                }
            }
            throw new Exception("No empty slot to add question");
        }
        public void CorrectExam()
        {
            int score = 0;
            foreach (var pair in QuestionAnswerDictionary)
            {
                Question q = pair.Key;
                Answer studentAnswer = pair.Value;

                if (q.CheckAnswer(studentAnswer))
                {
                    score += q.Marks;
                }
            }
            Console.WriteLine($"Final Score: {score}");
        }
        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public override string ToString()
        {
            return $"Exam for {Subject?.Name}, Time: {Time}, Questions: {NumberOfQuestions}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Exam other)
                return Time == other.Time && NumberOfQuestions == other.NumberOfQuestions;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Time, NumberOfQuestions);
        }
    }
}

