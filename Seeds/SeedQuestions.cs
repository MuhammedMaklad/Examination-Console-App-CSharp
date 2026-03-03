using Day7.Models.AnswerModels;
using Day7.Models.QuestionModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Seeds
{
  internal static class SeedQuestions
  {
    public static List<Question> CreateTrueFalseQuestions()
    {
      TrueFalseQuestion q1 = new TrueFalseQuestion(
          2,
          "C# Basics",
          "C# is a statically typed language.",
          new Answer(1, "True")
      );

      TrueFalseQuestion q2 = new TrueFalseQuestion(
          2,
          "OOP Concept",
          "Interfaces can have constructors in C#.",
          new Answer(2, "False")
      );
      TrueFalseQuestion q3 = new TrueFalseQuestion(
          2,
          "Data Types",
          "The default value of bool is false.",
          new Answer(1, "True")
      );
      return new List<Question> { q1, q2, q3 };
    }

    public static List<Question> CreateChooseOneQuestions()
    {
      var q1Answers = new Answer[] {
        new Answer(1, "readonly"),
        new Answer(2, "const"),
        new Answer(3, "var"),
        new Answer(4, "static")
      };
      var q1 = new ChooseOneQuestion(3, "C# Keywords", "Which keyword declares a compile-time constant?", q1Answers[1], q1Answers);

      var q2Answers = new Answer[] {
        new Answer(1, "public"),
        new Answer(2, "protected"),
        new Answer(3, "static"),
        new Answer(4, "private")
      };
      var q2 = new ChooseOneQuestion(2, "OOP", "Which of the following is NOT an access modifier?", q2Answers[2], q2Answers);

      var q3Answers = new Answer[] {
        new Answer(1, "List<T>"),
        new Answer(2, "Dictionary<TKey, TValue>"),
        new Answer(3, "Queue<T>"),
        new Answer(4, "Stack<T>")
      };
      var q3 = new ChooseOneQuestion(3, "Collections", "Which collection stores key/value pairs?", q3Answers[1], q3Answers);

      var q4Answers = new Answer[] {
        new Answer(1, "ArgumentNullException"),
        new Answer(2, "DivideByZeroException"),
        new Answer(3, "InvalidOperationException"),
        new Answer(4, "IndexOutOfRangeException")
      };
      var q4 = new ChooseOneQuestion(2, "Exceptions", "Which exception is thrown when dividing by zero?", q4Answers[1], q4Answers);

      return new List<Question> { q1, q2, q3, q4 };
    }

    public static List<Question> CreateChooseAllQuestions()
    {
      var q1Answers = new Answer[] {
        new Answer(1, "int"),
        new Answer(2, "string"),
        new Answer(3, "bool"),
        new Answer(4, "object")
      };
      var q1Correct = new List<Answer> { q1Answers[0], q1Answers[2] };
      var q1 = new ChooseAllQuestion(3, "C# Types", "Which of the following are value types?", q1Correct, new AnswerList(q1Answers));

      var q2Answers = new Answer[] {
        new Answer(1, "public"),
        new Answer(2, "private"),
        new Answer(3, "static"),
        new Answer(4, "protected")
      };
      var q2Correct = new List<Answer> { q2Answers[0], q2Answers[1], q2Answers[3] };
      var q2 = new ChooseAllQuestion(3, "OOP", "Which of the following are access modifiers?", q2Correct, new AnswerList(q2Answers));

      var q3Answers = new Answer[] {
        new Answer(1, "Stack<T>"),
        new Answer(2, "Queue<T>"),
        new Answer(3, "List<T>"),
        new Answer(4, "ConcurrentQueue<T>")
      };
      var q3Correct = new List<Answer> { q3Answers[1], q3Answers[3] };
      var q3 = new ChooseAllQuestion(2, "Collections", "Which of the following are FIFO collections?", q3Correct, new AnswerList(q3Answers));

      var q4Answers = new Answer[] {
        new Answer(1, "ArgumentNullException"),
        new Answer(2, "IndexOutOfRangeException"),
        new Answer(3, "InvalidOperationException"),
        new Answer(4, "DivideByZeroException")
      };
      var q4Correct = new List<Answer> { q4Answers[1], q4Answers[2] };
      var q4 = new ChooseAllQuestion(2, "Exceptions", "Which of the following indicate an invalid operation or index out of range?", q4Correct, new AnswerList(q4Answers));

      return new List<Question> { q1, q2, q3, q4 };
    }

    //public static List<Question> GetAllQusetions()
    //{

    //}
  }
}
