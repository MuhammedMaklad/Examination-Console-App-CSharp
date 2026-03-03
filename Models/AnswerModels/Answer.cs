using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Models.AnswerModels
{
  internal class Answer : IComparable<Answer>
  {
    int id;
    public int Id
    {
      get => id; set
      {
        id = value > 0 ? value : throw new ArgumentOutOfRangeException(nameof(value), "Id must be greater than 0.");
      }
    }

    string text;
    public string Text
    {
      get => text; set
      {
        text = string.IsNullOrEmpty(value) ? throw new ArgumentException("Text cannot be null or empty.", nameof(value)) : value;
      }
    }

    public Answer(int _id, string _text)
    {
      Id = _id;
      Text = _text;
    }
    public override string ToString()
    {
      return $"Answer Id: {Id}, Text: {Text}";
    }

    public override bool Equals(object? obj)
    {
      if (obj is not null && obj is Answer other)
        return id == other.id && text == other.text;
      return false;
    }

    public override int GetHashCode()
    {
      return HashCode.Combine(Id, Text);
    }
    public int CompareTo(Answer? other)
    {
      return other is null ? 1 : Id.CompareTo(other.Id);
    }
  }
}
