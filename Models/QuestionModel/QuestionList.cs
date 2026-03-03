using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Models.QuestionModels
{
  internal class QuestionList : List<Question>
  {
    public static int FileCounter { get; set; } = 1;
    string filePath;

    public QuestionList(string fileName)
    {
      filePath = $"C:\\Users\\HP\\source\\repos\\Day7\\Logs\\QuestionsLogs\\{fileName}_{FileCounter}.txt";
      FileCounter++;
    }
    public new void Add(Question question)
    {
      base.Add(question);
      LogQuestionToFile(question);
    }

    private void LogQuestionToFile(Question question)
    {
      try
      {
        using (StreamWriter writer = new StreamWriter(filePath, append: true))
        {
          writer.WriteLine($"=== Question Logged at {DateTime.Now} ===");
          writer.WriteLine($"Type: {question.GetType().Name}");
          writer.WriteLine($"Header: {question.Header}");
          writer.WriteLine($"Body: {question.Body}");
          writer.WriteLine($"Marks: {question.Marks}");
          writer.WriteLine($"Answers Count: {question.Answers.Count}");

          for (int i = 0; i < question.Answers.Count; i++)
          {
            writer.WriteLine($"  Answer {i + 1}: {question.Answers[i]!.Text}");
          }

          if (question is ChooseAllQuestion chooseAll)
          {
            writer.WriteLine($"Correct Answers: {string.Join(", ", chooseAll.CorrectAnswers.ConvertAll(a => a.Id))}");
          }
          else if (question.CorrectAnswer != null)
          {
            writer.WriteLine($"Correct Answer: {question.CorrectAnswer.Id}");
          }

          writer.WriteLine("==========================================");
          writer.WriteLine();
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error logging question to file: {ex.Message}");
      }
    }
  }
}
