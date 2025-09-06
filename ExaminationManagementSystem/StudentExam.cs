using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationManagementSystem
{
    internal class StudentExam
    {
        public Exam Exam { get; set; }
        public Student Student { get; set; }
        public int Mark { get; set; }
        public StudentExam(Exam exam, Student student)
        {
            Exam = exam;
            Student = student;
            Mark = 0;        
        }
        public void TakeExam()
        {
            if (Student.examood[Exam] == ExamMood.Finished)
            {
                Console.WriteLine("Exam finished");
                return;
            }
            Student.examood[Exam] = ExamMood.Queued;
            Console.WriteLine("============start exam============");
            Console.WriteLine($"Time of the exam: {Exam.StartTime}");
            Console.WriteLine($"number of question: {Exam.NumQuestions}");
            foreach (var question in Exam.questions)
            {
                question.Display();  
                string answer = Console.ReadLine();
                Exam.StudentAnswers.Add((question, answer));
                if (question.CheckAnswer(answer))
                {
                    Mark += question.Degree;
                }
            }
            Student.examood[Exam] = ExamMood.Finished;
            Console.WriteLine("The exam submited successfully.");
            Console.WriteLine($"Your mark is: {Mark}");
        }
    }
}
