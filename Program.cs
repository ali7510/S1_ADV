using System.Collections;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;

namespace S1__ADV
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Range<double> r = new Range<double>(3.9, 25.3);
            //Console.WriteLine(r.IsInRange(5));
            //Console.WriteLine(r.Length());
            #endregion

            #region Q2
            //ArrayList arr = new ArrayList() { 1.1, 2.2, 3.3, 4.4, 5.5 };
            //ReversedList.ReverseIt<double>(ref arr);
            //foreach(double i in arr)
            //{
            //    Console.Write($"{i}, ");
            //}
            #endregion

            #region Q3
            //List<int> list = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13 };
            //List<int> newList = EvenList.GetEven(list);
            //foreach (int i in newList)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Q4
            //FixedSizeList<int> list = new FixedSizeList<int>(5);
            //list.Add(1);
            //list.Add(2);
            //list.Add(3);
            //Console.WriteLine(list.getSize());
            //list.Add(6);
            //list.Print();
            //Console.WriteLine(list.Get(4));
            #endregion

            #region Q5
            //Console.WriteLine(StringManipulation.FirstNonRepeatedChar("rrergegepgenprgeefffgged"));
            #endregion
        }
    }
}
