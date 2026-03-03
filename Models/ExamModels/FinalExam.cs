using Day7.Models.AnswerModels;
using Day7.Models.QuestionModels;
using Day7.Models.SubjectModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Models.ExamModels
{
  internal class FinalExam : BaseExam
  {
    public FinalExam(BaseExam other) : base(other)
    {
    }

    public FinalExam(int time, int numberOfQuestions, Subject subject) : base(time, numberOfQuestions, subject)
    {
    }

    public override object Clone()
    {
      return new FinalExam(this);
    }

    public override void ShowExam()
    {
      Console.WriteLine("\n════════════════════════════════════════════════");
      Console.WriteLine("            FINAL EXAM SUBMISSION               ");
      Console.WriteLine("════════════════════════════════════════════════\n");

      Console.WriteLine("Your answers have been recorded:");
      Console.WriteLine(new string('=', 50));

      int questionNumber = 1;

      foreach (var kvp in QuestionAnswerDictionary)
      {
        Question question = kvp.Key;
        Answer studentAnswer = kvp.Value;

        Console.WriteLine($"\nQuestion {questionNumber}:");
        question.Display();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\nYour Answer: {studentAnswer?.Text ?? "No answer provided"}");
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(new string('-', 50));

        questionNumber++;
      }

      Console.WriteLine("\n════════════════════════════════════════════════");
      Console.WriteLine("  Your exam has been submitted successfully!    ");
      Console.WriteLine("  Results will be announced later.              ");
      Console.WriteLine("════════════════════════════════════════════════\n");
    }
  }
}
