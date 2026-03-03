using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace Day7.Order
{
  internal readonly struct HiringDate : IComparable<HiringDate>, IEquatable<HiringDate>
  {
    public int Year { get; }
    public int Month { get; }
    public int Day { get; }

    public HiringDate(int day, int month, int year)
    {
      if (year < 1 || year > 9999)
        throw new ArgumentOutOfRangeException(nameof(year), "Year must be between 1 and 9999.");
      if (month < 1 || month > 12)
        throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");
      if (day < 1 || day > DateTime.DaysInMonth(year, month))
        throw new ArgumentOutOfRangeException(nameof(day), $"Day must be between 1 and {DateTime.DaysInMonth(year, month)} for the given month/year.");

      Year = year;
      Month = month;
      Day = day;
    }

    public int CompareTo(HiringDate other)
    {
      if (Year != other.Year)
      {
        return Year.CompareTo(other.Year);
      }
      if (Month != other.Month)
      {
        return Month.CompareTo(other.Month);
      }
      return Day.CompareTo(other.Day);
    }

    public override string ToString()
    {
      return $"{Day:D2}/{Month:D2}/{Year:D4}";
    }

    public bool Equals(HiringDate other)
    {
      return Year == other.Year && Month == other.Month && Day == other.Day;
    }

    public override bool Equals(object? obj)
    {
      return obj is HiringDate other && Equals(other);
    }

    public override int GetHashCode()
    {
      return HashCode.Combine(Year, Month, Day);
    }

    public static bool operator ==(HiringDate left, HiringDate right) => left.Equals(right);
    public static bool operator !=(HiringDate left, HiringDate right) => !(left == right);
  }

  enum EmpGender: byte
  {
    M, F
  }

  [Flags]
  enum EmpSecurityPrivilege : byte
  {
    Guest = 1,
    Developer = 2,
    Secretary = 4,
    DBA = 8
  }
  internal struct Employee: IComparable<Employee>, IEquatable<Employee>

  {
    string name;
    public string Name { get => name; set => name = value; }

    int id;
    public int Id { get => id; set => id = value; }

    decimal salary;
    public decimal Salary { get => salary; set=> salary = value; }

    EmpGender empGender;
    public EmpGender EmpGender { get => empGender; set => empGender = value; }
    
    EmpSecurityPrivilege empSecurityPrivilege;

    public EmpSecurityPrivilege EmpSecurityPrivilege { get=> empSecurityPrivilege; set => empSecurityPrivilege = value; }

    HiringDate hiringDate;
    public HiringDate HiringDate { get=> hiringDate; set => hiringDate = value; }


    public Employee(int _id, string _name, decimal _salary,
      EmpGender _empGender, EmpSecurityPrivilege _empSecurityPrivilege,
      HiringDate _hiringDate)
    {
      id = _id;
      name = _name;
      salary = _salary;
      empGender = _empGender;
      empSecurityPrivilege = _empSecurityPrivilege;
      hiringDate = _hiringDate;
    }

    override public string ToString()
    {
      return $"Id: {id}, Name: {name}, Salary: {salary}, Employee Gender: {empGender}" +
        $", Employee Security Privilege: {empSecurityPrivilege}, Hiring Date: {hiringDate}";
    }
    public int CompareTo(Employee other)
    {
      return HiringDate.CompareTo(other.HiringDate);
    }

    public bool Equals(Employee other)
    {
      return Id == other.Id && Name == other.Name && Salary == other.Salary &&
        EmpGender == other.EmpGender && EmpSecurityPrivilege == other.EmpSecurityPrivilege &&
        HiringDate.Equals(other.HiringDate);
    }

    public override bool Equals(object? obj)
    {
      return obj is Employee other && Equals(other);
    }

    override public int GetHashCode()
    {
      return HashCode.Combine(Id, Name, Salary, EmpGender, EmpSecurityPrivilege, HiringDate);
    }
    public static bool operator ==(Employee left, Employee right) => left.Equals(right);
    public static bool operator !=(Employee left, Employee right) => !(left == right);

    //public Employee this[int Id]
    //{
    //  get
    //  {

    //  }
    //}
  }
}
