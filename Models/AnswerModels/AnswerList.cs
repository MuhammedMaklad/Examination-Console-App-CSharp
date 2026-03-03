using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Models.AnswerModels
{
  internal class AnswerList
  {
    //List<Answer> Answers;
    public Answer[] Answers { get; set; }
    public int NumberOfAnswers { get; set; }

    public AnswerList(int _numberOfAnswer = 2)
    {
      Answers = new Answer[_numberOfAnswer];
      NumberOfAnswers = _numberOfAnswer;
    }
    public AnswerList(params Answer[] answers)
    {
      if (answers.Length < NumberOfAnswers)
        throw new ArgumentException("At least two answer must be provided.", nameof(answers));

      NumberOfAnswers = answers.Length;
      Answers = new Answer[NumberOfAnswers];

      for (int i = 0; i < answers.Length; i++)
      {
        if (answers[i] == null)
          throw new ArgumentException($"Answer at index {i} cannot be null.", nameof(answers));
        Count++;
        Answers[i] = answers[i];
      }


    }
    public int Count { get; set; } = 0;
    public void AddAnswer(Answer answer)
    {
      if (Count > NumberOfAnswers)
        throw new InvalidOperationException("Cannot add more answers than the specified number of answers.");
      Answers[Count++] = answer;
    }

    public void DisplayAnswers()
    {
      foreach (var answer in Answers)
      {
        Console.WriteLine($"{answer.Id} - {answer.Text}");
      }
    }

    public Answer? this[int index]
    {
      get
      {
        if (index < 0 || index >= Count)
          throw new IndexOutOfRangeException("Index is out of range.");
        return Answers[index];
      }
      set
      {
        if (index < 0 || index >= Count)
          throw new IndexOutOfRangeException("Index is out of range.");
        if (value is null)
          throw new ArgumentNullException(nameof(value), "Answer cannot be null.");
        Answers[index] = value;
      }
    }
    public Answer? GetAnswerById(int Id)
    {
      foreach(var answer in Answers)
      {
        if(answer.Id == Id) return answer;
      }
      return null;
    }
    public List<int> GetAnswersIds()
    {
      List<int> ids = new List<int>();
      foreach (var answer in Answers)
      {
        ids.Add(answer.Id);
      }
      return ids;
    }

    public string GetAnswersIdsAsString()
    {
      string ans = string.Empty;
      foreach (var answer in Answers)
      {
        ans += Convert.ToString(answer.Id) + ", ";

      }
      return ans.TrimEnd().Substring(0, ans.Length - 2);
    }

    #region Indexer to access answers by their Id
    //public Answer? this[int id]
    //{
    //  get
    //  {
    //    foreach (var answer in Answers)
    //    {
    //      if (answer.Id == id)
    //        return answer;
    //    }
    //    return null;
    //  }

    //  set
    //  {
    //    foreach (var answer in Answers)
    //    {
    //      if (answer.Id == id)
    //      {
    //        answer.Text = value?.Text;
    //        return;
    //      }
    //    }
    //  }
    //}
    #endregion

  }
}
