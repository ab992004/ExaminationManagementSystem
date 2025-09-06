using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationManagementSystem
{
    internal class Instructor
    {
        static int cnt = 0;
        public List<Course> Courses;
        public Instructor(string password = "123", string name = "Unknown Instructor", string specialization = null)
        {
            InstructorId = cnt++;
            Name = name;
            Specialization = specialization;
            Password = password;
            Courses = new List<Course>();
        }
        public int InstructorId { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Specialization { get; set; }
        public string PrintDetails()
        {
            return $"Instructor id: {InstructorId}, Name: {Name}, Specialization: {Specialization}";
        }
        public void AddExam(Course course)
        {
            Exam exam = course.Exam;
            while (true)
            {
                Console.WriteLine("How many question you want?");
                exam.NumQuestions = Convert.ToInt32(Console.ReadLine());
                try
                {
                    CheckNumQues(exam.NumQuestions);
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return;
                }
            }
            
            int choice;
            for (int i = 0; i < exam.NumQuestions; i++)
            {
                Console.WriteLine("Type of Question you want\n1:true or false Question\n2:Choose One Question\n3:MultipleChoice Question\nChoose between numbers(1,2,3)");
                choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        TrueFalseQuestion TF = new TrueFalseQuestion();
                        
                        TF.Type = QuestionType.TrueOrFalse;
                        Console.WriteLine("Enter the question Level");
                        TF.Level = Console.ReadLine();
                        Console.WriteLine("Enter the question");
                        TF.Body = Console.ReadLine();
                        Console.WriteLine("Enter the question mark");
                        TF.Degree = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("Answer? (true,false):");
                        TF.CorrectAnswer = Convert.ToBoolean(Console.ReadLine());
                        exam.questions.Add(TF);
                        break;
                    case 2:

                        ChooseOneQuestion COQ = new ChooseOneQuestion();
                        COQ.Type = QuestionType.ChooseOne;
                        Console.WriteLine("Enter the question Level");
                        COQ.Level = Console.ReadLine();
                        Console.WriteLine("Enter the question");
                        COQ.Body = Console.ReadLine();
                        Console.WriteLine("Enter the question mark");
                        COQ.Degree = Convert.ToInt32(Console.ReadLine());
                        exam.questions.Add(COQ);
                        for (int j = 0; j < 4; j++)
                        {
                            Console.WriteLine($"Enter option {j + 1}:");
                            string option = Console.ReadLine();
                            COQ.Options.Add(option);
                        }
                        Console.WriteLine("Answer? Choose one answer from(1,2,3,4):");
                        COQ.CorrectAnswer = Console.ReadLine();
                        break;
                    case 3:
                        MultipleChoiceQuestion MCQ = new MultipleChoiceQuestion();
                        MCQ.Type = QuestionType.MultipleChoice;
                        Console.WriteLine("Enter the question Level");
                        MCQ.Level = Console.ReadLine();
                        Console.WriteLine("Enter the question");
                        MCQ.Body = Console.ReadLine();
                        Console.WriteLine("Enter the question mark");
                        MCQ.Degree = Convert.ToInt32(Console.ReadLine());
                        for(int j = 0; j < 4; j++)
                        {
                            Console.WriteLine($"Enter option {j + 1}:");
                            string option = Console.ReadLine();
                            MCQ.Options.Add(option);
                        }
                        Console.WriteLine("Choose all that apply (comma separated).");
                        string ans = Console.ReadLine();
                        MCQ.CorrectAnswers = ans.Split(',').Select(a => a.Trim()).ToList();
                        exam.questions.Add(MCQ);
                        break;
                }

            }
            exam.Start(course);
        }
        static void CheckNumQues(int num)
        {
            if (num <= 0)
            {
                throw new Exception("Number of questions must be greater than zero.");
            }
        }
    }
}