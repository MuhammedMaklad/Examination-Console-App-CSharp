using Day7.Models.AnswerModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Models.QuestionModels
{
  internal class ChooseOneQuestion : Question
  {
    public int NumberOfAnswers { get; set; } = 4;
    public ChooseOneQuestion(int _marks, string _header, string _body) : base(_marks, _header, _body)
    {
      Answers = new AnswerList(NumberOfAnswers);
    }
    public ChooseOneQuestion(int _marks, string _header, string _body, Answer _correctAnswer, Answer[] answers )
      :base(_marks, _header, _body)
    {
      CorrectAnswer = _correctAnswer;
      Answers = new AnswerList(answers);
    }
    public override bool CheckAnswer(Answer studentAnswer)
    {
      return studentAnswer is not null ?CorrectAnswer == studentAnswer 
        : throw new ArgumentNullException(nameof(studentAnswer), "Student answer cannot be null.");
    }
    public override void Display(){
      Console.WriteLine($"{Header}:\t\t\t\t\t(Marks:{Marks})\n{Body}\n\n");
      Answers.DisplayAnswers();
    }
  
  }
}
