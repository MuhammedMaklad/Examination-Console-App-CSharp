using Day7.Models.ExamModels;
using Day7.Models.SubjectModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Event
{
  internal class ExamEventArgs
  {
    public Subject Subject { get; }
    public BaseExam Exam { get; }

    public ExamEventArgs(Subject subject, BaseExam exam)
    {
      Subject = subject;
      Exam = exam;
    }
  }
}
