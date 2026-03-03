using Day7.Event;
using Day7.Models.AnswerModels;
using Day7.Models.ExamModels;
using Day7.Models.QuestionModels;
using Day7.Order;
using Day7.Seeds;

namespace Day7
{
  internal class Program
  {
    //public delegate void ExamStartedHandler(object sender, ExamEventArgs e);
    //public event EventHandler<ExamEventArgs> ExamStarted;
    public delegate void ExamStartedHandler(object sender, ExamEventArgs e);

    static void Main(string[] args)
    {
      #region SortArrays of Employees
      //Employee[] EmpArr = new Employee[3]
      //{
      //  new Employee(1, "DBA User", 70000m, EmpGender.M, EmpSecurityPrivilege.DBA, new HiringDate(1,1,2020)),
      //  new Employee(2, "Guest User", 30000m, EmpGender.F, EmpSecurityPrivilege.Guest, new HiringDate(15,6,2021)),
      //  new Employee(3, "Security Officer", 90000m, EmpGender.M,
      //    EmpSecurityPrivilege.Guest | EmpSecurityPrivilege.Developer | EmpSecurityPrivilege.Secretary | EmpSecurityPrivilege.DBA,
      //    new HiringDate(10,3,2019))
      //};

      //Console.WriteLine("Employees before sorting:\n\n");
      //foreach (var emp in EmpArr)
      //{
      //  Console.WriteLine(emp);
      //}
      //Console.WriteLine("\n\nEmployees after sorting:\n\n");
      //Array.Sort(EmpArr);
      //foreach (var emp in EmpArr)
      //{
      //  Console.WriteLine(emp);
      //}
      #endregion


      #region Sort Array of Point3D
      //Point3D[] points =
      //{
      //  new Point3D(1.0, 2.0, 3.0),
      //  new Point3D(4.0, 5.0, 6.0),
      //  new Point3D(1.0, 2.0, 2.0)
      //};
      //Array.Sort(points);
      //Console.WriteLine("\nPoints after sorting:\n\n");
      //foreach (var point in points)
      //{
      //  Console.WriteLine(point);
      //}
      #endregion

      try
      {
        Console.WriteLine("══════════════════════════════════════════════════════");
        Console.WriteLine("    EXAMINATION MANAGEMENT SYSTEM                     ");
        Console.WriteLine("══════════════════════════════════════════════════════\n");

        var student = SeedStudents.CreateStudent;
        Console.WriteLine(student);
        
        var subject = SeedSubjects.CreateSubject;
        Console.WriteLine(subject);

        subject.EnrollStudent(student);
        

        var particalExam = SeedExams.CreatePracticeExam;
        var finalExam = SeedExams.CreateFinalExam;

        List<Question> questions = new List<Question>();

        questions.AddRange(SeedQuestions.CreateTrueFalseQuestions());
        questions.AddRange(SeedQuestions.CreateChooseOneQuestions());
        questions.AddRange(SeedQuestions.CreateChooseAllQuestions());

        var shuffleQuestions = questions.OrderBy(x => Guid.NewGuid()).ToList();

        
        int typeOfExam;
        do
        {
          Console.WriteLine("Select Exam Type:");
          Console.WriteLine("1 - Practice Exam");
          Console.WriteLine("2 - Final Exam");
          Console.Write("\nYour choice( 1 / 2 ): ");
          Console.ForegroundColor = ConsoleColor.Green;
          int.TryParse(Console.ReadLine(), out typeOfExam);
          Console.ForegroundColor = ConsoleColor.White;

        } while (typeOfExam != 1 && typeOfExam != 2);

        string examFileName = typeOfExam == 1 ? "Pratice" : "Final";
        
        BaseExam exam = ((typeOfExam == 1) ? particalExam : finalExam);

        QuestionList questionList = new QuestionList(examFileName);

        
        AddQuestionToExam(exam, questionList, shuffleQuestions);

        ////Demonstrate Repository with Generics
        //Repository<BaseExam> examRepository = new Repository<BaseExam>();
        //examRepository.Add(practiceExam);
        //examRepository.Add(finalExam);
        //examRepository.Sort();

        exam.Start();
        
        foreach (var q in exam.Questions)
        {
          q.Display();
          string answersIds = q.Answers.GetAnswersIdsAsString();
          if (q.GetType() == typeof(TrueFalseQuestion) || q.GetType() == typeof(ChooseOneQuestion))
          {
            int userAnswer;
            do
            {
              Console.Write($"Enter your answer must be in [{answersIds}]->\t");
              Console.ForegroundColor = ConsoleColor.Green;
              int.TryParse(Console.ReadLine(), out userAnswer);
              Console.ForegroundColor = ConsoleColor.White;

            } while (!q.Answers.GetAnswersIds().Contains(userAnswer));

            var answer = q.Answers.GetAnswerById(userAnswer);
            exam.QuestionAnswerDictionary[q] = answer!;
          }
          else
          {
            Console.Write($"Enter all correct answers as comma-separated ids [{answersIds}]: ");
            var input = Console.ReadLine() ?? "";
            var ids = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                           .Select(s => int.TryParse(s.Trim(), out var v) ? v : -1)
                           .Where(v => v > 0 && q.Answers.GetAnswersIds().Contains(v))
                           .ToList();
            foreach (var val in ids)
            {
              Console.Write($"{val} ");
            }
            Console.WriteLine();
            var studentAnswers = ids.Select(id => q.Answers.GetAnswerById(id)!).ToList();
            exam.QuestionAnswersDictionary[q] = studentAnswers;
          }
          
        }
        
        exam.Stop();
        
        Console.WriteLine("\n\n");
        exam.ShowExam();
        //Console.WriteLine("----------------- here ---------------");


      }
      catch {
        throw;
      }

    }

    static void AddQuestionToExam(BaseExam exam, QuestionList questionList, List<Question> questions)
    {
      for (int i = 0; i < exam.NumberOfQuestions; i++)
      {
        exam.Questions[i] = questions[i];
        exam.QuestionAnswerDictionary[questions[i]] = exam.Questions[i].CorrectAnswer;
        questionList.Add(questions[i]);
      }
    }

  }
}
