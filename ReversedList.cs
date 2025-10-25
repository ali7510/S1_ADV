using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1__ADV
{
    internal static class ReversedList
    {
        public static void ReverseIt<T>(ref ArrayList list)
        {
            ArrayList newArray = new ArrayList();
            for(int i = list.Count - 1; i >= 0; i--)
            {
                newArray.Add(list[i]);
            }
            list = newArray;
        }
    }
}
