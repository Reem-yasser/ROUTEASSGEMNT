using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam_02
{
    internal abstract class Exam
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public List<Question> Questions { get; set; }

        public Exam(int time, int numOfQuestions)
        {
            Time = time;
            NumberOfQuestions = numOfQuestions;
            Questions = new List<Question>();
        }
        internal abstract void ShowExam();
    }
}
