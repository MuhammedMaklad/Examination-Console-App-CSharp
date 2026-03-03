using Day7.Models.StudentModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Seeds
{
  internal static class SeedStudents
  {

    public static List<Student> Students { get; set; }

    static SeedStudents()
    {
      
      Students = CreateStudents();
    }
    public static List<Student> CreateStudents()
    {
      var std1 = new Student(1, "Muhammed");
      var std2 = new Student(2, "Ahmed");
      var std3 = new Student(3, "Ali");
      return new List<Student>() { std1, std2, std3}; 
    }

    public static Student CreateStudent => Students[0];
    
  }
}
