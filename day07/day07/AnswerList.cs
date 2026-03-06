using System;
using System.Collections.Generic;
using System.Text;

namespace day07
{
    public class AnswerList
    {
        private Answer[] answers;
        private int count;

        public int Count
        {
            get { return count; }
        }


        public AnswerList()
        {
            answers = new Answer[2];
            count = 0;
        }

        public void Add(Answer answer)
        {
            if (count == answers.Length)
            {
                Answer[] newArray = new Answer[answers.Length * 2];

                for (int i = 0; i < answers.Length; i++)
                {
                    newArray[i] = answers[i];
                }

                answers = newArray;
            }

            answers[count] = answer;
            count++;
        }

        public Answer GetById(int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (answers[i].Id == id)
                    return answers[i];
            }

            return null;
        }

        public Answer this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return answers[index];

                throw new IndexOutOfRangeException();
            }
        }
    }
}
