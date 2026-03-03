using Day7.Models.AnswerModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Models.QuestionModels
{
  internal abstract class Question
  {
    string header;
    public string Header { get => header; set { 
      header = string.IsNullOrEmpty(value) ? throw new ArgumentException("Header cannot be null or empty.", nameof(value)) : value;
      } }

    string body;
    public string Body { get => body; set{ 
       body = string.IsNullOrEmpty(value) ? throw new ArgumentException("Body cannot be null or empty.", nameof(value)) : value;
      } }

    int marks;
    public int Marks { get => marks; set { 
        marks = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value), "Marks must be greater than 0.");
      } }

    public AnswerList Answers { get; set; }

    public Answer CorrectAnswer { get; set; }


    protected Question(int _marks, string _header, string _body)
    {
      Marks = _marks;
      Header = _header;
      Body = _body;
    }
    public abstract void Display();
    public abstract bool CheckAnswer(Answer studentAnswer);

    public override string ToString()
    {
      return $"Question: {Header}\n{Body}\nMarks: {Marks}";
    }

    public override bool Equals(object? obj)
    {
      if (obj is Question other)
      {
        return Header == other.Header && Body == other.Body && Marks == other.Marks;
      }
      return false;
    }

    public override int GetHashCode()
    {
      return HashCode.Combine(Header, Body, Marks);
    }
    public static bool operator ==(Question left, Question right) => left.Equals(right);
    public static bool operator !=(Question left, Question right) => !(left == right);
  }
}
