using Day7.Models.AnswerModels;
using Day7.Models.QuestionModels;
using Day7.Models.SubjectModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Models.ExamModels
{
  internal class PracticeExam : BaseExam
  {
    public PracticeExam(int time, int numberOfQuestions, Subject subject) : base(time, numberOfQuestions, subject)
    {
    }
    public PracticeExam(PracticeExam practiceExam) : base(practiceExam)
    {
    }
    public override object Clone()
    {
      return new PracticeExam(this);
    }

    public override void ShowExam()
    {
      Console.WriteLine("\n═══════════════════════════════════════════════");
      Console.WriteLine("           PRACTICE EXAM RESULTS                ");
      Console.WriteLine("════════════════════════════════════════════════\n");

      int questionNumber = 1;
      int totalScore = 0;
      int earnedScore = 0;

      foreach (var q in Questions)
      {
       
        Console.WriteLine($"Question {questionNumber}:");
        q.Display();
        Answer? studentAnswer = null;
        bool isCorrect = false;
        if (q is ChooseAllQuestion chooseAll)
        {
          var studentAnswers = QuestionAnswersDictionary[q];
          Console.WriteLine($"Correct Answers: {string.Join(", ", chooseAll.CorrectAnswers.ConvertAll(a => a.Text))}");
          isCorrect = chooseAll.CheckAnswer(studentAnswers);
        }
        else
        {
          QuestionAnswerDictionary.TryGetValue(q, out studentAnswer);
          Console.WriteLine($"\nYour Answer: {studentAnswer?.Text ?? "No answer provided"}");
          Console.WriteLine($"Correct Answer: {q.CorrectAnswer?.Text}");
          if (studentAnswer is not null)
          {
            isCorrect = q.CheckAnswer(studentAnswer);
          }
        }

        totalScore += q.Marks;

        if (isCorrect)
        {
          Console.ForegroundColor = ConsoleColor.Green;
          Console.WriteLine($"CORRECT");
          earnedScore += q.Marks;
        }
        else
        {
          Console.ForegroundColor = ConsoleColor.Red;
          Console.WriteLine("INCORRECT");
        }

        Console.ResetColor();
        Console.WriteLine(new string('-', 50));
        questionNumber++;
      }

      Console.WriteLine("\n════════════════════════════════════════════════");
      Console.WriteLine($"  FINAL GRADE: {earnedScore}/{totalScore} ({(double)earnedScore / totalScore * 100:F2}%)");
      Console.WriteLine("════════════════════════════════════════════════\n");
    }
  }
}
