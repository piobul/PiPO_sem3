using System;
using System.Collections.Generic;
using System.Text;

namespace C8
{
    internal class QuestionSample : IQuestion
    {
        private List<IQuestion> questionList = new List<IQuestion>();

        public void Add(IQuestion question)
        {
            questionList.Add(question);
        }

        public void Ask()
        {
            foreach(IQuestion question in questionList)
            {
                question.Ask();
            }
        }
    }
}
