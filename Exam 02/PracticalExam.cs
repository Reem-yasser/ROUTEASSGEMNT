using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Exam_02
{
    internal class PracticalExam : Exam
    {
        public PracticalExam(int time, int numOfQuestions)
           : base(time, numOfQuestions) { }

        internal override void ShowExam()
        {
            Console.WriteLine("---- Practical Exam ----");

            int totalMarks = 0;
            int studentGrade = 0;
            var studentAnswers = new List<(Question question, Answer studentAnswer)>();

            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            foreach (var q in Questions)
            {
                if (stopwatch.Elapsed.TotalMinutes >= Time)
                {
                    Console.WriteLine("\nTime is over!");
                    break;
                }

                q.ShowQuestion();
                totalMarks += q.Mark;

                int chosenId = -1;
                bool inputReceived = false;

                Console.Write("Enter your Answer Id: ");

                var inputTask = Task.Run(() =>
                {
                    while (!inputReceived)
                    {
                        string input = Console.ReadLine();
                        if (int.TryParse(input, out chosenId) && chosenId >= 1 && chosenId <= q.AnswerList.Length)
                        {
                            inputReceived = true;
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice, try again.");
                            Console.Write("Enter your Answer Id: "); 
                        }
                    }
                });

                while (!inputReceived)
                {
                    if (stopwatch.Elapsed.TotalMinutes >= Time)
                    {
                        Console.WriteLine("\nTime is over!");
                        break;
                    }
                    Thread.Sleep(200); 
                }

                if (!inputReceived)
                    break; 

                Answer studentAnswer = q.AnswerList[chosenId - 1];
                studentAnswers.Add((q, studentAnswer));

                if (studentAnswer.AnswerId == q.RightAnswer.AnswerId)
                    studentGrade += q.Mark;

                Console.WriteLine();
            }

            stopwatch.Stop();

            Console.WriteLine("\n==== Exam Review ====");
            foreach (var entry in studentAnswers)
            {
                Console.WriteLine($"{entry.question.Header}: {entry.question.Body}");
                Console.WriteLine($"Your Answer: {entry.studentAnswer.AnswerText}");
                Console.WriteLine($"Correct Answer: {entry.question.RightAnswer.AnswerText}");
                Console.WriteLine();
            }

            Console.WriteLine($"Your Grade = {studentGrade} / {totalMarks}");
            Console.WriteLine($"Time taken: {stopwatch.Elapsed.Minutes} minutes {stopwatch.Elapsed.Seconds} seconds");
        }
    }
}
