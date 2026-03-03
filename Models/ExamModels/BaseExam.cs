using Day7.Event;
using Day7.Models.AnswerModels;
using Day7.Models.QuestionModels;
using Day7.Models.SubjectModels;
using static Day7.Program;

namespace Day7.Models.ExamModels
{
  internal abstract class BaseExam : ICloneable, IComparable<BaseExam>
  {

    int time;
    public int Time { get => time; set { 
        time = value > 0 ? value : throw new ArgumentException("Time must be greater than 0.");
      } }

    int numberOfQuestions;
    public int NumberOfQuestions { get => numberOfQuestions; set { 
        numberOfQuestions = value > 0 ? value : throw new ArgumentException("Number of questions must be greater than 0.");
      }
    }
    Question[] questions;
    public Question[] Questions { get => questions; set {
        if (value == null || value.Length == 0)
          throw new ArgumentException("Questions array cannot be null or empty.");
        questions = value;
      }
    }

    Dictionary<Question, Answer> questionAnswerDictionary;

    public Dictionary<Question, Answer> QuestionAnswerDictionary { get => questionAnswerDictionary; set {
        questionAnswerDictionary = value;
      }
    }
    Dictionary<Question, List<Answer>> questionAnswersDictionary;

    public Dictionary<Question, List<Answer>> QuestionAnswersDictionary
    {
      get => questionAnswersDictionary;
      set
      {
        questionAnswersDictionary = value;
      }
    }
    Subject subject;
    public Subject Subject
    {
      get => subject; set
      {
        if (value == null)
          throw new ArgumentException("Subject cannot be null.");

        subject = value;
      }
    }
    ExamMode mode;
    public ExamMode Mode
    {
      get => mode;
      set
      {
        mode = value;
        if (mode == ExamMode.Starting)
        {
          OnExamStarted(new ExamEventArgs(Subject, this));
        }
      }
    }

    protected BaseExam(int _time, int _numberOfQuestions, Subject _subject)
    {
      time = _time;
      numberOfQuestions = _numberOfQuestions;
      mode = ExamMode.Queued;
      Subject = _subject;
      Questions = new Question[numberOfQuestions];
      QuestionAnswerDictionary = new Dictionary<Question, Answer>();
      QuestionAnswersDictionary = new Dictionary<Question, List<Answer>>();
    }
    protected BaseExam(BaseExam other)
    {
      Time = other.Time;
      NumberOfQuestions = other.NumberOfQuestions;
      Mode = other.Mode;
      Subject = (Subject)other.Subject.Clone();
      Questions = (Question[])other.Questions.Clone();
      QuestionAnswerDictionary =
          new Dictionary<Question, Answer>(other.QuestionAnswerDictionary);
      QuestionAnswersDictionary = new Dictionary<Question, List<Answer>>(other.questionAnswersDictionary);
    }
    //Methods:
    public abstract void ShowExam();
    public virtual void Start()
    {
      Mode = ExamMode.Starting;
      Console.WriteLine($"\n{new string('=', 50)}");
      Console.WriteLine($"Exam Started!");
      Console.WriteLine($"Subject: {Subject.Name}");
      Console.WriteLine($"Time: {Time} minutes");
      Console.WriteLine($"Number of Questions: {NumberOfQuestions}");
      Console.WriteLine($"{new string('=', 50)}\n");
    }
    public virtual void Stop() {
      Mode = ExamMode.Finished;
      Console.WriteLine($"\n{new string('=', 50)}");
      Console.WriteLine("Exam Finished!");
      Console.WriteLine($"{new string('=', 50)}\n");
    }
    public int CorrectExam()
    {
      int totalScore = 0;
      int earnedScore = 0;
      int numberOfCorrectQuestions = 0;

      foreach (var kvp in QuestionAnswerDictionary)
      {
        Question question = kvp.Key;
        Answer studentAnswer = kvp.Value;

        totalScore += question.Marks;
        if (question.CheckAnswer(studentAnswer))
        {
          earnedScore += question.Marks;
          numberOfCorrectQuestions++;
        }
      }
      foreach (var kvp in QuestionAnswersDictionary)
      {
        Question question = kvp.Key;
        List<Answer> studentAnswers = kvp.Value;

        totalScore += question.Marks;
        if (question is ChooseAllQuestion other && other.CheckAnswer(studentAnswers))
        {
          earnedScore += question.Marks;
        }
      }
      return earnedScore;
    }

    
    public override string ToString()
    {
      return "Exam for subject: " + Subject.Name + ", Time: " + Time + " minutes, Number of Questions: " + NumberOfQuestions;
    }
    //o Equals()
    public override bool Equals(object obj)
    {
      var other = obj as BaseExam;
      if (other is null || this.GetType() != other.GetType())
        return false;
      if (ReferenceEquals(this, other))
        return true;
      return Time == other.Time &&
             NumberOfQuestions == other.NumberOfQuestions &&
             Subject.Equals(other.Subject) &&
             Mode == other.Mode;
    }
    public override int GetHashCode()
    {
      return HashCode.Combine(Time, NumberOfQuestions, Subject, Mode);
    }

    public abstract object Clone();

    public int CompareTo(BaseExam? other)
    {
      if (other == null) return 1;
      if(Time == other.Time)
        return NumberOfQuestions.CompareTo(other.NumberOfQuestions);
      return Time.CompareTo(other.Time);
    }
    // add exam

    public event ExamStartedHandler ExamStarted;
    protected virtual void OnExamStarted(ExamEventArgs e)
    {
      ExamStarted?.Invoke(this, e);
      Subject?.NotifyStudents(this);
    }
  }
  
}
