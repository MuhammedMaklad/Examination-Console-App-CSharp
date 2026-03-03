using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Order
{
  internal class Point3D(double x, double y, double z) 
    : IComparable<Point3D>, ICloneable
  {
    public double X { get; set; } = x;
    public double Y { get; set; } = y;
    public double Z { get; set; } = z;
    public Point3D(): this(0.0, 0.0, 0.0)
    {
      
    }

    public Point3D(Point3D other) : this(other.X, other.Y, other.Z)
    {
      
    }
    public override string ToString()
    {
      return $"({x}, {y}, {z})";
    }

    public static explicit operator string(Point3D point)
    {
      return point.ToString();
    }

    public override bool Equals(object? obj)
    {
      if (obj is Point3D other)
      {
        return x == other.X && y == other.Y && z == other.Z;
      }
      return false;
    }

    public override int GetHashCode()
    {
      return HashCode.Combine(x, y, z);
    }

    public int CompareTo(Point3D? other)
    {
      if (other is null) return 1;
      int c = X.CompareTo(other.X);
      if (c != 0) return c;
      return Y.CompareTo(other.Y);
    }

    public object Clone()
    {
      return new Point3D(X, Y, Z);
    }

    public static bool operator ==(Point3D left, Point3D right) => left.Equals(right);
    public static bool operator !=(Point3D left, Point3D right) => !(left == right);
  }
}
