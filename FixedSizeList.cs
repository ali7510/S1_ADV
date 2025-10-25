using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1__ADV
{
    internal class FixedSizeList<T> where T : IComparable<T>
    {
        private int Capacity;
        private int Size;
        List<T> arr;
        public FixedSizeList(int cap)
        {
            Size = 0;
            Capacity = cap;
            arr = new List<T>(Capacity);
        }
        
        public void Add(T item)
        {
            if (Size +1 <= Capacity)
            {
                arr.Add(item);
                Size++;
            }
            else
            {
                throw new Exception("Cannot insert in a full list");
            }
        }

        public T Get(int index)
        {
            if (index >= Capacity || index < 0)
            {
                throw new IndexOutOfRangeException();
            }
            else if (index < Capacity && index >= Size)
            {
                return default;
            }
            else{
                return arr[index];
            }
        }

        public int getSize() { return Size; }

        public void Print()
        {
            foreach(T i in arr)
            {
                Console.WriteLine($"{i} ");
            }
        }
    }
}
