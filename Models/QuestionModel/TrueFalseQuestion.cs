using Day7.Models.AnswerModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Models.QuestionModels
{
  internal class TrueFalseQuestion : Question
  {
    public TrueFalseQuestion(int _marks, string _header, string _body) : base(_marks, _header, _body)
    {
      Answers = new AnswerList(2);
      Answers.AddAnswer(new Answer(1, "True"));
      Answers.AddAnswer(new Answer(2, "False"));
    }

    public TrueFalseQuestion(int _marks, string _header, string _body, Answer _correctAnswer)
      : base(_marks, _header, _body)
    {
      Answers = new AnswerList(2);
      Answers.AddAnswer(new Answer(1, "True"));
      Answers.AddAnswer(new Answer(2, "False"));
      CorrectAnswer = _correctAnswer;
    }
    public override bool CheckAnswer(Answer studentAnswer)
    {
      return studentAnswer is not null ? CorrectAnswer == studentAnswer:
        throw new ArgumentNullException(nameof(studentAnswer), "Student answer cannot be null.");
    }

    public override void Display()
    {
      Console.WriteLine($"{Header}:\t\t\t\t\t(Marks:{Marks})");
      Console.WriteLine($"{Body}");
      Answers.DisplayAnswers();
    }
  }
}
