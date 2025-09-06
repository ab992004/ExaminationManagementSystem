using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExaminationManagementSystem
{
   
    enum QuestionType
    {
        TrueOrFalse ,
        ChooseOne ,
        MultipleChoice 
    }
    internal abstract class Question
    {
        public string Body { get; set; }
        public int Degree { get; set; }
        public string Level { get; set; }
        public QuestionType Type { get; set; }
        public abstract void Display();
        public abstract bool CheckAnswer(string answer);
    }
    internal class TrueFalseQuestion : Question
    {
        private bool correctAnswer;
        public bool CorrectAnswer { get => correctAnswer; set => correctAnswer = value; }

        public override void Display()
        {
            Console.WriteLine($"{Body} (True/False)");
        }

        public override bool CheckAnswer(string answer)
        {
            return bool.TryParse(answer, out bool userAnswer) && userAnswer == CorrectAnswer;
        }
    }
    internal class ChooseOneQuestion : Question
    {
        public List<string> Options = new List<string>();
        private string correctAnswer;
        public string CorrectAnswer { get => correctAnswer; set => correctAnswer = value; }

        public override void Display()
        {
            Console.WriteLine(Body);
            for (int i = 0; i < Options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
            Console.WriteLine("Choose one option.");
        }

        public override bool CheckAnswer(string answer)
        {
            return answer.Trim().Equals(CorrectAnswer, StringComparison.OrdinalIgnoreCase);
        }
    }
    internal class MultipleChoiceQuestion : Question
    {
        public List<string> Options = new List<string>();
        public List<string> CorrectAnswers = new List<string>();
        public override void Display()
        {
            Console.WriteLine(Body);
            for (int i = 0; i < Options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Options[i]}");
            }
            Console.WriteLine("Choose all that apply (comma separated).");
        }

        public override bool CheckAnswer(string answer)
        {
            var userAnswers = answer.Split(',').Select(a => a.Trim()).ToList();
            return !CorrectAnswers.Except(userAnswers, StringComparer.OrdinalIgnoreCase).Any() && !userAnswers.Except(CorrectAnswers, StringComparer.OrdinalIgnoreCase).Any();
        }
    }
}
