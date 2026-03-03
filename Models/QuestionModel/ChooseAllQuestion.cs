using System;
using System.Collections.Generic;
using System.Text;
using Day7.Models.AnswerModels;

namespace Day7.Models.QuestionModels
{
  internal class ChooseAllQuestion : Question
  {
    public List<Answer> CorrectAnswers { get; set; }

    public ChooseAllQuestion(int _marks, string _header, string _body)
      :base(_marks, _header, _body)
    {
      CorrectAnswers = new List<Answer>();
    }
    public ChooseAllQuestion(int _marks, string _header, string _body, List<Answer> _correctAnswers, AnswerList _answerList)
      :base(_marks, _header, _body)
    {
      CorrectAnswers = _correctAnswers.Count <= 1 ? throw new ArgumentException(nameof(_correctAnswers), "you must provide at least 2 answers") : _correctAnswers;
      Answers = _answerList;
    }

    public sealed override bool CheckAnswer(Answer studentAnswer)
    {
      throw new NotImplementedException();
    }

    public bool CheckAnswer(List<Answer> studentAnswers)
    {
      int counter = 0;
      foreach(var answer in studentAnswers)
      {
        if(CorrectAnswers.Contains(answer))
          counter++;
      }
      return counter == CorrectAnswers.Count;
    }

    public override void Display()
    {
      Console.WriteLine($"{Header}:\t\t\t\t\t(Marks:{Marks})\n{Body}");
      Console.WriteLine("Choose ALL correct answers:");
      Answers.DisplayAnswers();
    }

    public override string ToString()
    {
      return $"Choose All Question: {Header} ({Marks} marks) - {CorrectAnswers.Count} correct answer(s)";
    }
  }
}
