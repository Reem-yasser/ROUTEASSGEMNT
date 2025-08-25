using System.Collections;
using System.Diagnostics;


namespace Exam_02
{
    internal class Program
    {
        static int ReadInt(string message)
        {
            int value;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Invalid input, please enter a number: ");
            }
            return value;
        }
        public static bool ConfirmStartExam()
        {
            while (true)
            {
                Console.Write("Are you ready for the exam? (y/n): ");
                string answer = Console.ReadLine().Trim().ToLower();

                if (answer == "y")
                    return true;
                else if (answer == "n")
                    return false;
                else
                    Console.WriteLine("Invalid input. Please enter 'y' for yes or 'n' for no.");
            }
        }


        static void Main(string[] args)
        {
            int subjectId = ReadInt("Enter Subject ID: ");

            string subjectName;
            while (true)
            {
                Console.Write("Enter Subject Name: ");
                subjectName = Console.ReadLine();
                if (int.TryParse(subjectName, out _))
                {
                    Console.WriteLine("Sorry, enter a valid subject name (not a number).");
                }
                else if (string.IsNullOrWhiteSpace(subjectName))
                {
                    Console.WriteLine("Subject name cannot be empty.");
                }
                else
                {
                    break;
                }
            }

            Subject subject = new Subject(subjectId, subjectName);

            int examType = ReadInt("Choose Exam Type (1 = Final, 2 = Practical): ");
            int time = ReadInt("Enter Exam Time (minutes): ");
            int numQuestions = ReadInt("Enter Number of Questions: ");

            Exam exam;
            if (examType == 1)
                exam = new FinalExam(time, numQuestions);
            else
                exam = new PracticalExam(time, numQuestions);

            for (int i = 0; i < numQuestions; i++)
            {
                Console.WriteLine($"\n--- Enter Question {i + 1} ---");

                int qType;
                if (exam is FinalExam)
                {
                    qType = ReadInt("Choose Question Type (1 = True/False, 2 = MCQ): ");
                }
                else
                {
                    qType = 2;
                    Console.WriteLine("Question Type: MCQ (Practical Exam)");
                }

                Console.Write("Enter Question Header: ");
                string header = Console.ReadLine();

                Console.Write("Enter Question Body: ");
                string body = Console.ReadLine();

                int mark = ReadInt("Enter Mark for this Question: ");

                Answer[] answers;
                Answer rightAnswer;

                if (qType == 1)                       // True/False
                {
                    answers = new Answer[2];
                    answers[0] = new Answer(1, "True");
                    answers[1] = new Answer(2, "False");

                    int correctId;
                    do
                    {
                        correctId = ReadInt("Enter Correct Answer Id (1=True, 2=False): ");
                    } while (correctId < 1 || correctId > 2);

                    rightAnswer = answers[correctId - 1];
                }
                else                                     // MCQ
                {
                    int numAnswers = ReadInt("Enter Number of Answers: ");

                    answers = new Answer[numAnswers];
                    ArrayList uniqueAnswers = new ArrayList();

                    for (int j = 0; j < numAnswers; j++)
                    {
                        Console.Write($"Answer {j + 1} Text: ");
                        string answerText = Console.ReadLine();

                        while (uniqueAnswers.Contains(answerText))
                        {
                            Console.Write("Sorry, this answer is duplicated. Enter a new answer: ");
                            answerText = Console.ReadLine();
                        }
                        uniqueAnswers.Add(answerText);
                        answers[j] = new Answer(j + 1, answerText);
                    }

                    int correctId;
                    do
                    {
                        correctId = ReadInt("Enter Correct Answer Id: ");
                    } while (correctId < 1 || correctId > numAnswers);

                    rightAnswer = answers[correctId - 1];
                }

                Question q;
                if (qType == 1)
                    q = new True_False_Q(header, body, mark, answers, rightAnswer);
                else
                    q = new MCQ_Q(header, body, mark, answers, rightAnswer);

                exam.Questions.Add(q);
            }

            subject.CreateExam(exam);

            Console.WriteLine($"\n==== {subject} ====");

            Console.Clear();

         
            if (ConfirmStartExam())
            {
                subject.SubjectExam.ShowExam();
            }
            else
            {
                Console.WriteLine("Exam cancelled.");
            }
        }
    }
}
