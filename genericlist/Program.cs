using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace genericlist
{
    /*
     * list contains
     * 1.Add(T item)
     * 2.Insert(index,item)
     * 3.Remove(item)
     * 4.RemoveAt(Index)
     * 5.Count()
     * 6.Contains(item)
     * 7.Indexof(item)
     * 8.Clear()
     * 9.Sort()
     * 10.ToArray()
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> l=new List<int>();
            l.Add(10);
            l.Add(20);
            l.Add(30);
            l.Add(40);
            l.Add(50);
            Console.WriteLine("List of elements are:");
            foreach(int i in l)
            {
                Console.WriteLine(i);
            }
            l.Insert(2, 70);
            Console.WriteLine("List of elemnents after inserting are:");
            foreach (int i in l)
            {
                Console.WriteLine(i);
            }
            l.Remove(30);
            Console.WriteLine("List of elemnents after removing one element are:");
            foreach (int i in l)
            {
                Console.WriteLine(i);
            }
            l.RemoveAt(1);
            Console.WriteLine("List of elmenents after removing are:");
            foreach (int i in l)
            {
                Console.WriteLine(i);
            }
            l.Insert(3, 80);
            Console.WriteLine("List of elemnents after inserting are:");
            foreach (int i in l)
            {
                Console.WriteLine(i);   //10,70,40,80,50
            }
            int[] arr = new int[5];
            l.CopyTo(arr, 0);
            Console.WriteLine("My array elements are:");
            foreach(int i in arr)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("No.Of elements in an array is:" + l.Count());
            l.Sort();
            Console.WriteLine("Sorting array is:");
            foreach(int i in l)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine("Index of 70 is:" + l.IndexOf(70));
        }
    }
}
