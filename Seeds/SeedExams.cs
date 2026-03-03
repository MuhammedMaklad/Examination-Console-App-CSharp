using Day7.Models.ExamModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Seeds
{
  internal static class SeedExams
  {
    public static PracticeExam CreatePracticeExam =>
       new PracticeExam(60, 5, SeedSubjects.CreateSubject);

    public static FinalExam CreateFinalExam => new FinalExam(90, 5, SeedSubjects.CreateSubject);

  }
}
