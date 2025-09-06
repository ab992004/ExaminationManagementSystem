using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationManagementSystem
{
    internal class Exam
    {

        private DateTime startTime;
        private int numQuestions;
        private ExamMood examMood;
        public List<Question> questions = new List<Question>();
        public List<(Question question, string answer)> StudentAnswers { get; set; } = new List<(Question, string)>();

        public DateTime StartTime { get => startTime; set => startTime = value; }
        public int NumQuestions { get => numQuestions; set => numQuestions = value; }
        internal ExamMood ExamMood { get => examMood; set => examMood = value; }
        public void Start(Course course)
        {
            startTime = DateTime.Now;
            ExamMood = ExamMood.Starting;
            ExamStarted?.Invoke(course);
        }
        //public void Join()
        //{

        //    if (ExamMood != ExamMood.Starting)
        //    {
        //        Console.WriteLine("Exam is not started yet");
        //        return;
        //    }
        //    ExamMood = ExamMood.Queued;
        //    Console.WriteLine("============start exam============");
        //    Console.WriteLine($"Time of the exam: {startTime}");
        //    Console.WriteLine($"number of question: {numQuestions}");
        //    foreach (var question in questions)
        //    {
        //        Console.WriteLine(question.Body);
        //        string answer = Console.ReadLine();
        //        StudentAnswers.Add((question, answer));
        //        if (question.CheckAnswer(answer))
        //        {
        //            mark += question.Degree;
        //        }
        //    }
        //    ExamMood = ExamMood.Finished;
        //    Console.WriteLine("Exam finished");
        //    Console.WriteLine($"Your mark is: {mark}");
        //}
        public delegate void ExamStartedEventHandler(Course course);
        public event ExamStartedEventHandler? ExamStarted;
    }
}
enum ExamMood
{
    Starting,
    Queued, 
    Finished
}