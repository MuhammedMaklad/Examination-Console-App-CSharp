using System;
using System.Collections.Generic;
using System.Text;

namespace Day7.Repository
{
  internal class GenericRepo<T> where T : ICloneable, IComparable<T>
  {
    private T [] Arr;
    private int CurrentIndex = 0;
    public GenericRepo(int _size) { 
      Arr = new T[_size];
    }

    public void Add(T item)
    {
      if (CurrentIndex >= Arr.Length)
      {
        Console.WriteLine("Repository is full.");
        return;
      }
      Arr[CurrentIndex++] = item;
      //Arr[CurrentIndex++] = (T)item.Clone();
    }

    public void Remove(T item)
    {
      for (int i = 0; i < CurrentIndex; i++)
      {
        if (Arr[i].CompareTo(item) == 0)
        {
          for (int j = i; j < CurrentIndex - 1; j++)
          {
            Arr[j] = Arr[j + 1];
          }

          Arr[CurrentIndex - 1] = default!;
          CurrentIndex--;
          Console.WriteLine("Item removed.");
          return;
        }
      }

      Console.WriteLine("Item not found.");
    }

    public void Sort()
    {
      Array.Sort(Arr, 0, CurrentIndex);
    }

    public void GetAll()
    {
      for (int i = 0; i < CurrentIndex; i++)
      {
        Console.WriteLine(Arr[i]);
      }
    }
  }
}
