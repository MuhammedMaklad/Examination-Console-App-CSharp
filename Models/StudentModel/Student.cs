using Day7.Event;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Day7.Models.StudentModel
{
  internal class Student
  {
    int id;
    public int Id
    {
      get { return id; }
      set
      {
        id = value > 0 ? value : throw new ArgumentException("The ID must be greater than 0");
      }
    }
    string name;
    public string Name
    {
      get { return name; }
      set
      {
        if (value is null || string.IsNullOrEmpty(value))
          throw new ArgumentException("You must provide real name");
        name = value;
      }
    }

    public Student(int _id, string _name)
    {
      Id = _id;
      Name = _name;
    }

    //void OnExamStarted(object sender, ExamEventArgs e)

    public override string ToString()
    {
      return $"Student With Id: {Id}, Name: {Name}";
    }
    public override bool Equals(object? obj)
    {
      if (obj is not null && obj is Student other && this.GetType() == other.GetType())
      {
        if(Object.ReferenceEquals(this, other)) return true;
        return id == other.id && name == other.name;
      }
      return false;
    }
    public override int GetHashCode()
    {
      return HashCode.Combine(Id, Name);
    }

    public void OnExamStarted(object sender, ExamEventArgs e)
    {
      Console.WriteLine($"\n[NOTIFICATION] Student {Name} (ID: {Id}):");
      Console.WriteLine($"  Exam for subject '{e.Subject.Name}' is starting!");
      Console.WriteLine($"  Exam Type: {e.Exam.GetType().Name}");
      Console.WriteLine($"  Duration: {e.Exam.Time} minutes");
    }
  }
}
