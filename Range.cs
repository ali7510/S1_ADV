using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace S1__ADV
{
    internal class Range<T> where T : IComparable<T>, INumber<T>
    {
        private T Min;
        private T Max;
        public Range(T min, T max)
        {
            Min = min;
            Max = max;
        }

        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) > 0 && value.CompareTo(Max) < 0;
        }

        public T Length()
        {
            return Max - Min;
        }
    }
}
