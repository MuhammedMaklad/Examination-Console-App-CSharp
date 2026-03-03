using Day7.Models.SubjectModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Seeds
{
  internal static class SeedSubjects
  {
    public static List<Subject> Subjects { get; set; }
    static SeedSubjects()
    {
      Subjects = CreateSubjects();
    }
    public static List<Subject> CreateSubjects()
    {
      var s1 = new Subject(1, "CSharp");
      var s2 = new Subject(2, "OOP");
      var s3 = new Subject(3, "Data Structure");
      var s4 = new Subject(4, "Algorithm");
      return new List<Subject> { s1, s2, s3, s4}; 
    }

    public static Subject CreateSubject => Subjects[0];
  }
}
