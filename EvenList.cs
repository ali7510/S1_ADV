using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1__ADV
{
    internal static class EvenList
    {
        public static List<int> GetEven(List<int> list)
        {
            List<int> result = new List<int>();
            for(int i  = 0; i < list.Count; i++)
            {
                if (list[i] % 2 == 0)
                {
                    int num = list[i];
                    result.Add(num);
                }
            }
            return result;
        }
    }
}
