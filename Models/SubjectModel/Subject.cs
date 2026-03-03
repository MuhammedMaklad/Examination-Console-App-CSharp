using Day7.Event;
using Day7.Models.ExamModels;
using Day7.Models.StudentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Models.SubjectModels
{
  internal class Subject:ICloneable
  {
    string name;
    public string Name
    {
      get => name; set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Subject name cannot be null or whitespace.");
        name = value;
      }
    }

    int id;
    public int Id
    {
      get => id; set
      {
        if (value <= 0)
          throw new ArgumentException("Subject ID must be a positive integer.");
        id = value;
      }
    }

    List<Student>_enrolledStudents;

    public int StudentCount => _enrolledStudents.Count;

    public Student[] EnrollStudents => _enrolledStudents.ToArray();
    public Subject(Subject other) { 
      id = other.id;
      name = other.name;
      _enrolledStudents = other._enrolledStudents;
    }

    public Subject(int _id, string _name)
    {
      id = _id;
      name = _name;
      _enrolledStudents = new List<Student>();
    }

    public void EnrollStudent(Student student)
    {
      if (student is null)
        throw new ArgumentNullException(nameof(student), "You must provide valid student.");
      var check = _enrolledStudents.Find(x => x.Equals(student));
      if (check is null)
      _enrolledStudents.Add(student); 
      else 
        throw new ArgumentException(nameof(student), "Duplicate Student");
    }

    public void NotifyStudents(BaseExam exam)
    {
      for (int i = 0; i < StudentCount; i++)
      {
        _enrolledStudents[i].OnExamStarted(this, new ExamEventArgs(this, exam));
      }
    }

    public Student[] GetEnrolledStudents()
    {
      Student[] result = new Student[StudentCount];
      Array.Copy(_enrolledStudents.ToArray(), result, StudentCount);
      return result;
    }
    public override string ToString()
    {
      return $"Subject ID: {id}, Name: {name}";
    }

    public override bool Equals(object obj)
    {
      var other = obj as Subject;
      if (other is null)
        return false;
      if(this.GetType() != other.GetType())
        return false;
      if(Object.ReferenceEquals(this, other)) return true;
      return id == other.id && name == other.name;
    }

    public object Clone()
    {
      return new Subject(this);
    }
  }
}
