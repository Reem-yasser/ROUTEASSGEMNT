using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02
{
    internal class MCQ_Q : Question
    {
        public MCQ_Q(string header, string body, int mark, Answer[] answers, Answer rightAnswer)
       : base(header, body, mark, answers, rightAnswer) { }

        internal override void ShowQuestion()
        {
            Console.WriteLine(ToString());
            foreach (var ans in AnswerList)
                Console.WriteLine(ans);
        }
    }
}
